[CmdletBinding()]
param(
	[ValidateSet('Validate', 'ReadRecent', 'Append', 'SelfTest')]
	[string] $Action = 'Validate',
	[string] $Root = (Split-Path -Parent $PSScriptRoot),
	[string] $Kind,
	[string] $Id,
	[string] $Date,
	[string] $Summary,
	[string] $Evidence,
	[string] $Next,
	[string] $Detail
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

function Get-MemoryRoot([string] $RepositoryRoot) {
	return Join-Path $RepositoryRoot 'docs/memory'
}

function Get-HistoryPrefix([string] $HistoryKind) {
	switch ($HistoryKind) {
		'Session' { return 'SESSION' }
		'Test' { return 'TEST' }
		default { throw "Kind must be Session or Test; received '$HistoryKind'." }
	}
}

function Get-NumberedHistoryFiles([string] $MemoryRoot, [string] $HistoryKind) {
	$prefix = Get-HistoryPrefix $HistoryKind
	if (-not (Test-Path -LiteralPath $MemoryRoot -PathType Container)) { return @() }
	$found = @(Get-ChildItem -LiteralPath $MemoryRoot -File -Filter "${prefix}_HISTORY_*.md")
	$files = @()
	foreach ($file in $found) {
		if ($file.Name -notmatch "^${prefix}_HISTORY_(?<number>\d{4})\.md$") {
			throw "Malformed numbered history filename: $($file.Name)"
		}
		$files += [pscustomobject]@{ Path = $file.FullName; Number = [int]$Matches.number }
	}
	$files = @($files | Sort-Object Number)
	for ($i = 0; $i -lt $files.Count; $i++) {
		$expected = $i + 1
		if ($files[$i].Number -ne $expected) {
			throw "$HistoryKind history numbering gap: expected $('{0:D4}' -f $expected), found $('{0:D4}' -f $files[$i].Number)."
		}
	}
	return $files
}

function Read-CompactHistoryFile([string] $Path, [string] $HistoryKind, [int] $FileNumber) {
	$result = [System.Collections.Generic.List[object]]::new()
	$current = $null
	$entryNumber = 0
	foreach ($line in [System.IO.File]::ReadAllLines($Path)) {
		if ([string]::IsNullOrWhiteSpace($line)) { continue }
		if ($line -match '^## \[(?<date>\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(?:\.\d{1,7})?(?:Z|[+-]\d{2}:\d{2}))\] (?<id>[A-Za-z0-9][A-Za-z0-9._-]{1,63})$') {
			if ($null -ne $current) {
				if ([string]::IsNullOrEmpty($current.Body)) { throw "History post has no summary line: $Path / $($current.Id)" }
				$result.Add($current)
			}
			$timestamp = [DateTimeOffset]::MinValue
			if (-not [DateTimeOffset]::TryParse($Matches.date, [Globalization.CultureInfo]::InvariantCulture, [Globalization.DateTimeStyles]::RoundtripKind, [ref]$timestamp)) {
				throw "Invalid history timestamp in ${Path}: $($Matches.date)"
			}
			$entryNumber++
			$current = [pscustomobject]@{
				Kind = $HistoryKind
				FilePath = $Path
				FileNumber = $FileNumber
				EntryNumber = $entryNumber
				Timestamp = $timestamp
				Id = $Matches.id
				Header = $line
				Body = ''
				Detail = ''
			}
			continue
		}
		if ($line.StartsWith('## [', [StringComparison]::Ordinal)) { throw "Malformed history heading in ${Path}: $line" }
		if ($null -eq $current) {
			if ($line -match '^(#(?!#)\s|<!--|>)') { continue }
			throw "Unexpected content outside a history post in ${Path}: $line"
		}
		if ([string]::IsNullOrEmpty($current.Body)) {
			if ($line -notmatch '^- .+; evidence=\S+; next=\S+(?:; detail=.+)?$') {
				throw "Malformed summary/evidence/next line in $Path / $($current.Id)"
			}
			$current.Body = $line
			if ($line -match '; detail=(?<detail>.+)$') { $current.Detail = $Matches.detail }
			continue
		}
		throw "History post exceeds two physical lines or has malformed detail: $Path / $($current.Id)"
	}
	if ($null -ne $current) {
		if ([string]::IsNullOrEmpty($current.Body)) { throw "History post has no summary line: $Path / $($current.Id)" }
		$result.Add($current)
	}
	foreach ($record in $result) {
		$characterCount = $record.Header.Length + 1 + $record.Body.Length + 1
		if ($characterCount -gt 300) { throw "History post exceeds 300 characters: $Path / $($record.Id) ($characterCount)." }
	}
	if ($result.Count -eq 0) { throw "Numbered history file contains no posts: $Path" }
	if ($result.Count -gt 100) { throw "History file exceeds 100 posts: $Path ($($result.Count))." }
	return $result.ToArray()
}

function Get-LegacyHistoryIds([string] $MemoryRoot) {
	$legacyIds = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
	foreach ($name in @('SESSION_HISTORY.md', 'TEST_HISTORY.md')) {
		$path = Join-Path $MemoryRoot $name
		if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { continue }
		foreach ($line in [System.IO.File]::ReadLines($path)) {
			if ($line -match '^## (?<id>(?:CP|EV)-[A-Za-z0-9][A-Za-z0-9._-]*)(?:\s+—\s+.*)?$') { $null = $legacyIds.Add($Matches.id) }
		}
	}
	return ,$legacyIds
}

function Get-AllHistoryRecords([string] $MemoryRoot) {
	$records = [System.Collections.Generic.List[object]]::new()
	foreach ($historyKind in @('Session', 'Test')) {
		$files = @(Get-NumberedHistoryFiles $MemoryRoot $historyKind)
		for ($fileIndex = 0; $fileIndex -lt $files.Count; $fileIndex++) {
			$file = $files[$fileIndex]
			$fileRecords = @(Read-CompactHistoryFile $file.Path $historyKind $file.Number)
			if ($fileIndex -lt ($files.Count - 1) -and $fileRecords.Count -ne 100) {
				throw "History file must contain 100 posts before rollover: $($file.Path) ($($fileRecords.Count))."
			}
			foreach ($record in $fileRecords) {
				$records.Add($record)
			}
		}
	}
	$ids = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
	foreach ($record in $records) {
		if (-not $ids.Add($record.Id)) { throw "Duplicate history ID across session/test histories: $($record.Id)" }
	}
	$legacyIds = Get-LegacyHistoryIds $MemoryRoot
	foreach ($record in $records) {
		if ($legacyIds.Contains($record.Id)) { throw "New history ID collides with immutable legacy evidence: $($record.Id)" }
	}
	return $records.ToArray()
}

function Get-LegacyHistoryRecords([string] $MemoryRoot) {
	$legacy = [System.Collections.Generic.List[object]]::new()
	foreach ($historyKind in @('Session', 'Test')) {
		$name = if ($historyKind -eq 'Session') { 'SESSION_HISTORY.md' } else { 'TEST_HISTORY.md' }
		$path = Join-Path $MemoryRoot $name
		if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { continue }
		$lines = [System.IO.File]::ReadAllLines($path)
		for ($i = 0; $i -lt $lines.Count; $i++) {
			if ($lines[$i] -notmatch '^## (?<id>(?:CP|EV)-[A-Za-z0-9][A-Za-z0-9._-]*)(?:\s+—\s+.*)?$') { continue }
			$id = $Matches.id
			$timestamp = [DateTimeOffset]::MinValue
			if ($id -match '(?<stamp>\d{8}T\d{6}Z)') {
				$parsed = [DateTimeOffset]::MinValue
				if ([DateTimeOffset]::TryParseExact($Matches.stamp, "yyyyMMdd'T'HHmmss'Z'", [Globalization.CultureInfo]::InvariantCulture, [Globalization.DateTimeStyles]::AssumeUniversal, [ref]$parsed)) { $timestamp = $parsed.ToUniversalTime() }
			} else {
				for ($j = $i + 1; $j -lt $lines.Count -and $lines[$j] -notmatch '^## '; $j++) {
					if ($lines[$j] -match '(?i)\bdate:\s*(?<date>\d{4}-\d{2}-\d{2})') {
						$parsed = [DateTimeOffset]::MinValue
						if ([DateTimeOffset]::TryParseExact($Matches.date, 'yyyy-MM-dd', [Globalization.CultureInfo]::InvariantCulture, [Globalization.DateTimeStyles]::AssumeUniversal, [ref]$parsed)) { $timestamp = $parsed.ToUniversalTime() }
						break
					}
				}
			}
			$relative = "docs/memory/$name#$id"
			$legacy.Add([pscustomobject]@{
				Kind = $historyKind
				Id = $id
				Timestamp = $timestamp
				FileNumber = 0
				EntryNumber = $i
				Body = "- Legacy detail; evidence=$relative; next=TASK_STATE.md"
				Detail = ''
			})
		}
	}
	return $legacy.ToArray()
}

function Split-MarkdownCells([string] $Line) {
	$trimmed = $Line.Trim()
	if (-not $trimmed.StartsWith('|') -or -not $trimmed.EndsWith('|')) { return @() }
	return @($trimmed.Trim('|').Split('|') | ForEach-Object { $_.Trim() })
}

function Test-Roadmap([string] $RepositoryRoot) {
	$path = Join-Path (Get-MemoryRoot $RepositoryRoot) 'ROADMAP.md'
	if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Required roadmap is missing: $path (Orchestrator must initialize shared memory)." }
	$lines = [System.IO.File]::ReadAllLines($path)
	$nextMatches = [regex]::Matches(($lines -join "`n"), '(?m)^\s*\*\*NÄSTA:\s*(?<id>[A-Za-z0-9][A-Za-z0-9._-]*)\s*\*\*\s*$')
	if ($nextMatches.Count -ne 1) { throw "Roadmap must contain exactly one **NÄSTA: ID** marker; found $($nextMatches.Count)." }
	$expectedHeaders = @('ID', 'Prioritet', 'Tier', 'Beroenden', 'Acceptanskriterier', 'Status', 'Upplåsningsvillkor')
	$headerIndex = -1
	$headerCells = @()
	for ($i = 0; $i -lt $lines.Count; $i++) {
		$cells = @(Split-MarkdownCells $lines[$i])
		if ($cells.Count -eq $expectedHeaders.Count -and (($cells -join '|') -ceq ($expectedHeaders -join '|'))) {
			$headerIndex = $i
			$headerCells = $cells
			break
		}
	}
	if ($headerIndex -lt 0) { throw 'Roadmap-tabellen måste ha kolumnerna ID | Prioritet | Tier | Beroenden | Acceptanskriterier | Status | Upplåsningsvillkor.' }
	$tasks = [System.Collections.Generic.List[object]]::new()
	for ($i = $headerIndex + 1; $i -lt $lines.Count; $i++) {
		$cells = @(Split-MarkdownCells $lines[$i])
		if ($cells.Count -eq 0) { continue }
		$separatorCells = @($cells | Where-Object { $_ -notmatch '^:?-{3,}:?$' })
		if ($cells.Count -eq $expectedHeaders.Count -and $separatorCells.Count -eq 0) { continue }
		if ($cells.Count -ne $expectedHeaders.Count) { throw "Roadmap row must have seven cells at line $($i + 1)." }
		if ($cells[0] -notmatch '^[A-Za-z0-9][A-Za-z0-9._-]{1,63}$') { throw "Invalid roadmap task ID at line $($i + 1)." }
		if ($cells[1] -notmatch '^P[0-3]$') { throw "Invalid/missing priority for roadmap task $($cells[0])." }
		if ($cells[2] -notmatch '^[ABC]$') { throw "Invalid/missing Tier for roadmap task $($cells[0])." }
		if ([string]::IsNullOrWhiteSpace($cells[4]) -or [string]::IsNullOrWhiteSpace($cells[5])) { throw "Acceptance and status are required for roadmap task $($cells[0])." }
		if ($cells[5] -match '^(?i:deferred|uppskjuten|blockerad)\b') {
			if ([string]::IsNullOrWhiteSpace($cells[6]) -or $cells[6] -in @('—', '-', 'none', 'n/a')) { throw "Roadmap task $($cells[0]) with status '$($cells[5])' needs a concrete unlock condition." }
		}
		$dependencies = @()
		if ($cells[3] -notin @('—', '-', 'none', 'n/a')) {
			$dependencies = @($cells[3].Split(',') | ForEach-Object { $_.Trim() } | Where-Object { $_ })
		}
		$tasks.Add([pscustomobject]@{ Id = $cells[0]; Priority = $cells[1]; Tier = $cells[2]; Dependencies = $dependencies; Status = $cells[5] })
	}
	if ($tasks.Count -lt 10 -or $tasks.Count -gt 15) { throw "Roadmap must list 10–15 tasks; found $($tasks.Count)." }
	$taskIds = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
	foreach ($task in $tasks) {
		if (-not $taskIds.Add($task.Id)) { throw "Duplicate roadmap task ID: $($task.Id)" }
	}
	foreach ($task in $tasks) {
		foreach ($dependency in $task.Dependencies) {
			if (-not $taskIds.Contains($dependency)) { throw "Unresolved dependency '$dependency' in roadmap task $($task.Id)." }
		}
	}
	$nextId = $nextMatches[0].Groups['id'].Value
	$nextTask = @($tasks | Where-Object { $_.Id -eq $nextId })
	if ($nextTask.Count -ne 1) { throw "NEXT task '$nextId' is missing or ambiguous in roadmap." }
	if ($nextTask[0].Status -match '^(?i:done|complete|completed|closed)$') { throw "NEXT task '$nextId' is already complete." }
	return [pscustomobject]@{ Path = $path; TaskCount = $tasks.Count; NextId = $nextId }
}

function Invoke-Validate([string] $RepositoryRoot) {
	$memoryRoot = Get-MemoryRoot $RepositoryRoot
	$records = @(Get-AllHistoryRecords $memoryRoot)
	foreach ($historyKind in @('Session', 'Test')) {
		$files = @(Get-NumberedHistoryFiles $memoryRoot $historyKind)
		if ($files.Count -eq 0) { throw "No numbered $historyKind history files found; Orchestrator must initialize shared memory." }
	}
	$byFile = @($records | Group-Object FilePath)
	foreach ($group in $byFile) {
		if ($group.Count -gt 100) { throw "History file has more than 100 posts: $($group.Name)" }
	}
	$roadmap = Test-Roadmap $RepositoryRoot
	Write-Host "PASS: $($records.Count) compact history posts; both sequences contiguous; IDs unique; roadmap $($roadmap.TaskCount) tasks; NEXT=$($roadmap.NextId)."
}

function Get-RecentRecords([string] $MemoryRoot) {
	$records = @(Get-AllHistoryRecords $MemoryRoot)
	return @($records | Sort-Object @{ Expression = 'Timestamp' }, @{ Expression = 'FileNumber' }, @{ Expression = 'Kind' }, @{ Expression = 'EntryNumber' } | Select-Object -Last 10)
}

function Show-Recent([string] $MemoryRoot) {
	$recent = @(Get-RecentRecords $MemoryRoot)
	if ($recent.Count -eq 0) { Write-Host 'No compact numbered history posts found.'; return }
	foreach ($record in $recent) {
		Write-Output ("[{0}] {1} {2}: {3}" -f $record.Timestamp.ToUniversalTime().ToString('yyyy-MM-ddTHH:mm:ss.fffZ'), $record.Kind, $record.Id, $record.Body)
		if (-not [string]::IsNullOrEmpty($record.Detail)) { Write-Output $record.Detail }
	}
}

function New-CompactRecord([string] $RecordId, [string] $RecordDate, [string] $RecordSummary, [string] $RecordEvidence, [string] $RecordNext, [string] $RecordDetail) {
	if ($RecordId -notmatch '^[A-Za-z0-9][A-Za-z0-9._-]{1,63}$') { throw "Invalid history ID: '$RecordId'." }
	foreach ($value in @($RecordSummary, $RecordEvidence, $RecordNext, $RecordDetail)) {
		if ($null -ne $value -and $value -match '[\r\n]') { throw 'History fields must not contain line breaks.' }
	}
	if ([string]::IsNullOrWhiteSpace($RecordSummary) -or [string]::IsNullOrWhiteSpace($RecordEvidence) -or [string]::IsNullOrWhiteSpace($RecordNext)) {
		throw 'Summary, Evidence and Next are required.'
	}
	if ($RecordEvidence -match '\s' -or $RecordNext -match '\s') { throw 'Evidence and Next must be single-token references.' }
	$timestamp = [DateTimeOffset]::MinValue
	if (-not [DateTimeOffset]::TryParse($RecordDate, [Globalization.CultureInfo]::InvariantCulture, [Globalization.DateTimeStyles]::AssumeUniversal, [ref]$timestamp)) {
		throw "Invalid date/time: '$RecordDate'."
	}
	$dateText = $timestamp.ToUniversalTime().ToString('yyyy-MM-ddTHH:mm:ss.fffZ', [Globalization.CultureInfo]::InvariantCulture)
	$header = "## [$dateText] $RecordId"
	$body = "- $RecordSummary; evidence=$RecordEvidence; next=$RecordNext"
	if (-not [string]::IsNullOrWhiteSpace($RecordDetail)) { $body += "; detail=$RecordDetail" }
	$length = $header.Length + 1 + $body.Length + 1
	if ($length -gt 300) { throw "History post exceeds 300 characters ($length)." }
	return [pscustomobject]@{ Date = $dateText; Text = ($header + "`n" + $body) }
}

function Invoke-Append([string] $RepositoryRoot, [string] $HistoryKind, [string] $RecordId, [string] $RecordDate, [string] $RecordSummary, [string] $RecordEvidence, [string] $RecordNext, [string] $RecordDetail) {
	$null = Get-HistoryPrefix $HistoryKind
	$memoryRoot = Get-MemoryRoot $RepositoryRoot
	if (-not (Test-Path -LiteralPath $memoryRoot -PathType Container)) { New-Item -ItemType Directory -Path $memoryRoot -Force | Out-Null }
	$records = @(Get-AllHistoryRecords $memoryRoot)
	if (@($records | Where-Object { $_.Id -eq $RecordId }).Count -gt 0) { throw "History ID already exists globally: $RecordId" }
	if ((Get-LegacyHistoryIds $memoryRoot).Contains($RecordId)) { throw "History ID collides with immutable legacy evidence: $RecordId" }
	$newRecord = New-CompactRecord $RecordId $RecordDate $RecordSummary $RecordEvidence $RecordNext $RecordDetail
	$files = @(Get-NumberedHistoryFiles $memoryRoot $HistoryKind)
	$fileNumber = 1
	$targetPath = Join-Path $memoryRoot ((Get-HistoryPrefix $HistoryKind) + '_HISTORY_0001.md')
	if ($files.Count -gt 0) {
		$last = $files[-1]
		$posts = @($records | Where-Object { $_.Kind -eq $HistoryKind -and $_.FileNumber -eq $last.Number }).Count
		if ($posts -ge 100) {
			$fileNumber = $last.Number + 1
			if ($fileNumber -gt 9999) { throw 'History sequence exceeded four-digit filename capacity.' }
			$targetPath = Join-Path $memoryRoot (('{0}_HISTORY_{1:D4}.md' -f (Get-HistoryPrefix $HistoryKind), $fileNumber))
		} else {
			$fileNumber = $last.Number
			$targetPath = $last.Path
		}
	}
	if (-not (Test-Path -LiteralPath $targetPath -PathType Leaf)) {
		$title = if ($HistoryKind -eq 'Session') { '# Session history v5 — compact append-only posts' } else { '# Test history v5 — compact append-only posts' }
		[System.IO.File]::WriteAllText($targetPath, $title + "`n", [System.Text.UTF8Encoding]::new($false))
	}
	$existing = [System.IO.File]::ReadAllText($targetPath)
	$separator = if ($existing.Length -gt 0 -and -not $existing.EndsWith("`n", [StringComparison]::Ordinal)) { "`n" } else { '' }
	[System.IO.File]::AppendAllText($targetPath, $separator + $newRecord.Text + "`n", [System.Text.UTF8Encoding]::new($false))
	$null = Get-AllHistoryRecords $memoryRoot
	Write-Verbose "Appended $RecordId to $targetPath (post $(@($records | Where-Object { $_.Kind -eq $HistoryKind -and $_.FileNumber -eq $fileNumber }).Count + 1)/100)."
}

function Assert-Condition([bool] $Condition, [string] $Message) {
	if (-not $Condition) { throw "SelfTest failed: $Message" }
}

function Assert-Throws([scriptblock] $Operation, [string] $Message) {
	$threw = $false
	try { & $Operation } catch { $threw = $true }
	if (-not $threw) { throw "SelfTest failed: expected rejection: $Message" }
}

function Write-TestRoadmap([string] $RepositoryRoot, [string] $DeferredStatus = 'Deferred', [string] $DeferredUnlock = 'after T009 is complete') {
	$memoryRoot = Get-MemoryRoot $RepositoryRoot
	New-Item -ItemType Directory -Path $memoryRoot -Force | Out-Null
	$lines = [System.Collections.Generic.List[string]]::new()
	$lines.Add('# Test roadmap')
	$lines.Add('**NÄSTA: T002**')
	$lines.Add('')
	$lines.Add('| ID | Prioritet | Tier | Beroenden | Acceptanskriterier | Status | Upplåsningsvillkor |')
	$lines.Add('| --- | --- | --- | --- | --- | --- | --- |')
	for ($i = 1; $i -le 10; $i++) {
		$id = 'T{0:D3}' -f $i
		$dependency = if ($i -eq 1) { '—' } else { 'T{0:D3}' -f ($i - 1) }
		$status = if ($i -le 2) { 'Ready' } elseif ($i -eq 10) { $DeferredStatus } else { 'Planned' }
		$unlock = if ($i -eq 10) { $DeferredUnlock } else { '—' }
		$lines.Add("| $id | P1 | B | $dependency | deterministic acceptance $id | $status | $unlock |")
	}
	[System.IO.File]::WriteAllLines((Join-Path $memoryRoot 'ROADMAP.md'), $lines, [System.Text.UTF8Encoding]::new($false))
}

function Invoke-SelfTest {
	$tempParent = [System.IO.Path]::GetFullPath([System.IO.Path]::GetTempPath()).TrimEnd([System.IO.Path]::DirectorySeparatorChar, [System.IO.Path]::AltDirectorySeparatorChar)
	$scratchName = 'AgentMemory-SelfTest-' + [guid]::NewGuid().ToString('N')
	$scratch = [System.IO.Path]::GetFullPath((Join-Path $tempParent $scratchName))
	if ([System.IO.Path]::GetDirectoryName($scratch) -ne $tempParent -or [System.IO.Path]::GetFileName($scratch) -notmatch '^AgentMemory-SelfTest-[0-9a-f]{32}$') { throw 'Refusing self-test path outside its exact system-temp child.' }
	$ownerToken = [guid]::NewGuid().ToString('N')
	New-Item -ItemType Directory -Path $scratch | Out-Null
	[System.IO.File]::WriteAllText((Join-Path $scratch '.agentmemory-selftest-owner'), $ownerToken, [System.Text.UTF8Encoding]::new($false))
	try {
		Write-TestRoadmap $scratch
		$base = [DateTimeOffset]::UtcNow
		$boundaryDate = $base.ToString('yyyy-MM-ddTHH:mm:ss.fffZ', [Globalization.CultureInfo]::InvariantCulture)
		$boundaryId = 'MAX-300'
		$boundaryHeader = "## [$boundaryDate] $boundaryId"
		$boundarySuffix = '; evidence=e; next=n'
		$boundarySummaryLength = 300 - $boundaryHeader.Length - $boundarySuffix.Length - 4
		$boundaryRecord = New-CompactRecord $boundaryId $boundaryDate ('x' * $boundarySummaryLength) 'e' 'n' ''
		Assert-Condition ($boundaryRecord.Text.Length + 1 -eq 300) 'an exactly 300-character post is accepted'
		Assert-Throws { New-CompactRecord 'MAX-301' $boundaryDate (('x' * ($boundarySummaryLength + 1))) 'e' 'n' '' } 'a 301-character post is rejected'
		$boundaryPath = Join-Path $scratch 'exact-300.md'
		[System.IO.File]::WriteAllText($boundaryPath, "# Test`n$($boundaryRecord.Text)`n", [System.Text.UTF8Encoding]::new($false))
		$boundaryParsed = @(Read-CompactHistoryFile $boundaryPath 'Session' 1)
		Assert-Condition ($boundaryParsed.Count -eq 1) 'the parser accepts the exact 300-character boundary'
		for ($i = 1; $i -le 100; $i++) {
			$date = $base.AddSeconds($i).ToString('o', [Globalization.CultureInfo]::InvariantCulture)
			Invoke-Append $scratch 'Session' ('S-{0:D3}' -f $i) $date "record-$i" "evidence.md#EV-$i" 'next-step' ''
		}
		$memoryRoot = Get-MemoryRoot $scratch
		$sessionFiles = @(Get-NumberedHistoryFiles $memoryRoot 'Session')
		Assert-Condition ($sessionFiles.Count -eq 1) 'exactly 100 posts stay in one history file'
		$at100 = @(Get-AllHistoryRecords $memoryRoot | Where-Object { $_.Kind -eq 'Session' })
		Assert-Condition ($at100.Count -eq 100) 'exactly 100 posts are parsed and accepted'
		$date101 = $base.AddSeconds(101).ToString('o', [Globalization.CultureInfo]::InvariantCulture)
		Invoke-Append $scratch 'Session' 'S-101' $date101 'record-101' 'evidence.md#EV-101' 'next-step' ''
		$sessionFiles = @(Get-NumberedHistoryFiles $memoryRoot 'Session')
		Assert-Condition ($sessionFiles.Count -eq 2 -and $sessionFiles[0].Number -eq 1 -and $sessionFiles[1].Number -eq 2) 'post 101 rolls over to the next sequence file'
		for ($i = 1; $i -le 3; $i++) {
			$date = $base.AddSeconds(101 + $i).ToString('o', [Globalization.CultureInfo]::InvariantCulture)
			Invoke-Append $scratch 'Test' ('T-{0:D3}' -f $i) $date "test-record-$i" "tests.md#EV-$i" 'next-step' ''
		}
		Invoke-Validate $scratch
		$recent = @(Get-RecentRecords $memoryRoot)
		Assert-Condition ($recent.Count -eq 10) 'ReadRecent emits exactly the most recent ten total posts'
		$expected = @('S-095', 'S-096', 'S-097', 'S-098', 'S-099', 'S-100', 'S-101', 'T-001', 'T-002', 'T-003')
		Assert-Condition ((($recent | ForEach-Object { $_.Id }) -join ',') -ceq ($expected -join ',')) 'ReadRecent sorts chronologically across history types and file boundaries'

		$recentLegacyRoot = Join-Path $scratch 'recent-with-legacy'
		$recentLegacyMemory = Get-MemoryRoot $recentLegacyRoot
		$compactRecentDate = $base.AddSeconds(1).ToString('o', [Globalization.CultureInfo]::InvariantCulture)
		Invoke-Append $recentLegacyRoot 'Session' 'COMPACT-RECENT' $compactRecentDate 'compact record' 'evidence.md#EV-COMPACT' 'next-step' ''
		$futureLegacyId = 'EV-20991231T235959Z-FUTURE-LEGACY'
		[System.IO.File]::WriteAllText((Join-Path $recentLegacyMemory 'SESSION_HISTORY.md'), "## $futureLegacyId — future legacy evidence`n", [System.Text.UTF8Encoding]::new($false))
		$recentWithLegacy = @(Get-RecentRecords $recentLegacyMemory)
		Assert-Condition ($recentWithLegacy.Count -eq 1 -and $recentWithLegacy[0].Id -ceq 'COMPACT-RECENT') 'ReadRecent excludes a future-dated legacy record when fewer than ten compact posts exist'

		foreach ($status in @('Deferred', 'Uppskjuten', 'Blockerad')) {
			$roadmapTestRoot = Join-Path $scratch ('roadmap-' + $status)
			Write-TestRoadmap $roadmapTestRoot $status '—'
			Assert-Throws { Test-Roadmap $roadmapTestRoot } "$status roadmap task with placeholder unlock"
			Write-TestRoadmap $roadmapTestRoot $status 'after T009 is complete'
			$validRoadmap = Test-Roadmap $roadmapTestRoot
			Assert-Condition ($validRoadmap.TaskCount -eq 10) "$status roadmap task accepts a concrete unlock condition"
		}

		$badDateRoot = Join-Path $scratch 'bad-date'
		$badMemory = Get-MemoryRoot $badDateRoot
		New-Item -ItemType Directory -Path $badMemory -Force | Out-Null
		[System.IO.File]::WriteAllText((Join-Path $badMemory 'SESSION_HISTORY_0001.md'), "# Test`n## [not-a-date] BAD-DATE`n- malformed; evidence=e.md; next=step`n", [System.Text.UTF8Encoding]::new($false))
		Assert-Throws { Get-AllHistoryRecords $badMemory } 'malformed history heading'

		$longRoot = Join-Path $scratch 'too-long'
		$longMemory = Get-MemoryRoot $longRoot
		New-Item -ItemType Directory -Path $longMemory -Force | Out-Null
		$longBody = '- ' + ('x' * 270) + '; evidence=e.md; next=step'
		[System.IO.File]::WriteAllText((Join-Path $longMemory 'SESSION_HISTORY_0001.md'), "# Test`n## [$($base.ToString('yyyy-MM-ddTHH:mm:ss.fffZ'))] TOO-LONG`n$longBody`n", [System.Text.UTF8Encoding]::new($false))
		Assert-Throws { Get-AllHistoryRecords $longMemory } 'overlength history post'

		$duplicateRoot = Join-Path $scratch 'duplicate'
		$duplicateMemory = Get-MemoryRoot $duplicateRoot
		New-Item -ItemType Directory -Path $duplicateMemory -Force | Out-Null
		$stamp = $base.ToString('yyyy-MM-ddTHH:mm:ss.fffZ')
		$duplicatePost = "## [$stamp] GLOBAL-DUP`n- duplicate; evidence=e.md; next=step`n"
		[System.IO.File]::WriteAllText((Join-Path $duplicateMemory 'SESSION_HISTORY_0001.md'), "# Session`n$duplicatePost", [System.Text.UTF8Encoding]::new($false))
		[System.IO.File]::WriteAllText((Join-Path $duplicateMemory 'TEST_HISTORY_0001.md'), "# Test`n$duplicatePost", [System.Text.UTF8Encoding]::new($false))
		Assert-Throws { Get-AllHistoryRecords $duplicateMemory } 'globally duplicate session/test ID'

		$gapRoot = Join-Path $scratch 'numbering-gap'
		$gapMemory = Get-MemoryRoot $gapRoot
		New-Item -ItemType Directory -Path $gapMemory -Force | Out-Null
		[System.IO.File]::WriteAllText((Join-Path $gapMemory 'SESSION_HISTORY_0001.md'), "# Session`n", [System.Text.UTF8Encoding]::new($false))
		[System.IO.File]::WriteAllText((Join-Path $gapMemory 'SESSION_HISTORY_0003.md'), "# Session`n", [System.Text.UTF8Encoding]::new($false))
		Assert-Throws { Get-NumberedHistoryFiles $gapMemory 'Session' } 'numbering gap'

		$legacyCollisionRoot = Join-Path $scratch 'legacy-collision'
		$legacyCollisionMemory = Get-MemoryRoot $legacyCollisionRoot
		New-Item -ItemType Directory -Path $legacyCollisionMemory -Force | Out-Null
		[System.IO.File]::WriteAllText((Join-Path $legacyCollisionMemory 'SESSION_HISTORY.md'), "## CP-20261216T025428Z-Q1-001-CLOSE — PUBLISHED`n", [System.Text.UTF8Encoding]::new($false))
		Assert-Throws { Invoke-Append $legacyCollisionRoot 'Session' 'CP-20261216T025428Z-Q1-001-CLOSE' $date101 'collision' 'evidence.md#EV' 'next-step' '' } 'collision with immutable legacy post ID'
		Assert-Condition (@(Get-ChildItem -LiteralPath $legacyCollisionMemory -Filter 'SESSION_HISTORY_*.md' -File).Count -eq 0) 'legacy collision rejection writes no numbered history file'
		Write-Host 'PASS: SelfTest — 100/file, sequential rollover, latest 10 across boundaries, legacy exclusion, Swedish unlock validation, malformed/overlength/duplicate rejection and numbering-gap rejection.'
	}
	finally {
		$markerPath = Join-Path $scratch '.agentmemory-selftest-owner'
		if ((Test-Path -LiteralPath $markerPath -PathType Leaf) -and ([System.IO.File]::ReadAllText($markerPath) -ceq $ownerToken) -and ([System.IO.Path]::GetDirectoryName([System.IO.Path]::GetFullPath($scratch)) -eq $tempParent) -and ([System.IO.Path]::GetFileName($scratch) -match '^AgentMemory-SelfTest-[0-9a-f]{32}$')) {
			Remove-Item -LiteralPath $scratch -Recurse -Force
		} else {
			throw "SelfTest cleanup refused: ownership marker/path mismatch; scratch retained at $scratch"
		}
	}
}

switch ($Action) {
	'Validate' { Invoke-Validate $Root }
	'ReadRecent' { Show-Recent (Get-MemoryRoot $Root) }
	'Append' {
		if ([string]::IsNullOrWhiteSpace($Date)) { $Date = [DateTimeOffset]::UtcNow.ToString('o', [Globalization.CultureInfo]::InvariantCulture) }
		Invoke-Append $Root $Kind $Id $Date $Summary $Evidence $Next $Detail
		Write-Host "PASS: appended $Id to the $Kind history."
	}
	'SelfTest' { Invoke-SelfTest }
}
