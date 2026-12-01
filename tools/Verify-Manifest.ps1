<#
 ビルド後に、Activity 属性から統合された AndroidManifest.xml を検査する。
 使い方:  pwsh tools/Verify-Manifest.ps1  [-Configuration Debug]
#>
param([string]$Configuration = 'Debug')
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$proj = Join-Path $root 'src/Transfontor.Android/Transfontor.Android.csproj'

dotnet build $proj -c $Configuration | Out-Host
if ($LASTEXITCODE -ne 0) { throw 'build failed' }

$manifestPath = Get-ChildItem (Join-Path $root "src/Transfontor.Android/obj/$Configuration") `
    -Recurse -Filter AndroidManifest.xml | Where-Object { $_.FullName -match '[\\/]android[\\/]' } |
    Select-Object -First 1
if (-not $manifestPath) { throw 'generated AndroidManifest.xml not found under obj/' }
Write-Host "Manifest: $($manifestPath.FullName)"

[xml]$xml = Get-Content $manifestPath.FullName -Raw
$ns = New-Object Xml.XmlNamespaceManager($xml.NameTable)
$ns.AddNamespace('android', 'http://schemas.android.com/apk/res/android')

$errors = @()
$a = 'ProcessTextActivity'
$activity = $xml.SelectSingleNode("//activity[contains(@android:name,'$a')]", $ns)
if (-not $activity) { $errors += "activity $a not found" }
else {
    if ($activity.GetAttribute('exported', 'http://schemas.android.com/apk/res/android') -ne 'true') { $errors += 'ProcessTextActivity: android:exported != true' }
    $f = $activity.SelectSingleNode("intent-filter[action/@android:name='android.intent.action.PROCESS_TEXT']", $ns)
    if (-not $f) { $errors += 'intent-filter with PROCESS_TEXT not found' }
    else {
        if (-not $f.SelectSingleNode("category[@android:name='android.intent.category.DEFAULT']", $ns)) { $errors += 'category DEFAULT missing' }
        if (-not $f.SelectSingleNode("data[@android:mimeType='text/plain']", $ns)) { $errors += 'data mimeType text/plain missing' }
    }
}
$share = $xml.SelectSingleNode("//activity[contains(@android:name,'ShareTextActivity')]", $ns)
if (-not $share) { $errors += 'activity ShareTextActivity not found' }
else {
    if ($share.GetAttribute('exported', 'http://schemas.android.com/apk/res/android') -ne 'true') { $errors += 'ShareTextActivity: android:exported != true' }
    $sf = $share.SelectSingleNode("intent-filter[action/@android:name='android.intent.action.SEND']", $ns)
    if (-not $sf) { $errors += 'intent-filter with SEND not found' }
    else {
        if (-not $sf.SelectSingleNode("category[@android:name='android.intent.category.DEFAULT']", $ns)) { $errors += 'SEND: category DEFAULT missing' }
        if (-not $sf.SelectSingleNode("data[@android:mimeType='text/plain']", $ns)) { $errors += 'SEND: data mimeType text/plain missing' }
    }
}
$launcher = $xml.SelectSingleNode("//activity[intent-filter/action/@android:name='android.intent.action.MAIN']", $ns)
if (-not $launcher) { $errors += 'MAIN/LAUNCHER activity missing' }
$app = $xml.SelectSingleNode('//application', $ns)
if ($app.GetAttribute('icon', 'http://schemas.android.com/apk/res/android') -ne '@mipmap/ic_launcher') { $errors += 'application icon != @mipmap/ic_launcher' }
$perms = $xml.SelectNodes('//uses-permission', $ns) | ForEach-Object { $_.GetAttribute('name', 'http://schemas.android.com/apk/res/android') }
Write-Host "uses-permission: $($perms -join ', ')"

if ($errors.Count) { $errors | ForEach-Object { Write-Error $_ }; exit 1 }
Write-Host 'OK: manifest contains the required PROCESS_TEXT and SEND intent-filters.' -ForegroundColor Green
