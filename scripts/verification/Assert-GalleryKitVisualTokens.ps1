# Check each visual property independently, including setters and scalar resources.
# Layout comments on an element cannot exempt its other properties.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$root = Join-Path $PSScriptRoot '../../src/AtomUI.GalleryKit.Desktop/Controls'
$errorsFound = [Collections.Generic.List[string]]::new()
$visual = '^(.*(Padding|Margin|Spacing|Gutter|Thickness|Radius|Width|Height|FontSize|FontWeight|Brush|Color|Shadow|Duration)|Background|Foreground|Opacity)$'
$resources = '^(Color|SolidColorBrush|Thickness|CornerRadius|BoxShadows|FontWeight|Double|TimeSpan)$'

function Test-VisualValue([string]$File, [string]$Element, [string]$Property, [string]$Value) {
    $value = $Value.Trim()
    if (!$value -or $value.StartsWith('{') -or $value -in 'Auto', 'Transparent', '0') { return }
    if ($Property -in 'Width', 'Height' -and $value -eq 'NaN') { return }
    if ($Property -eq 'Opacity' -and $value -eq '1') { return }
    if ($Property -eq 'TokenTransitions.Duration' -and $value -match '^\w+Duration\w*$') { return }
    # The inspector's fixed details pane is part of the side-by-side width calculation.
    if ($File -eq 'SemanticPartPreviewTheme' -and $Property -eq 'Width' -and $value -eq '340' -and
        $Element -eq '^ /template/ Border#PART_InfoPane') { return }
    # Fake cards suppress the shadow irrespective of the current theme.
    if ($File -eq 'ShowCaseItemTheme' -and $Property -eq 'BoxShadow' -and $value -eq '0 0 0 0 #00000000' -and
        $Element -eq '^[IsFake=True] /template/ Border#PART_RootBorder') { return }
    $errorsFound.Add("$File.axaml [$Element] $Property = '$value'")
}

$files = Get-ChildItem $root -Recurse -Filter '*.axaml'
foreach ($file in $files) {
    [xml]$document = Get-Content -LiteralPath $file.FullName -Raw -Encoding utf8
    foreach ($node in $document.SelectNodes('//*')) {
        if ($node.LocalName -match $resources -and $node.HasChildNodes -and !$node.SelectSingleNode('*')) {
            Test-VisualValue $file.BaseName $node.LocalName $node.LocalName $node.InnerText
        }
        foreach ($attribute in $node.Attributes) {
            $property = $attribute.LocalName
            $element = $node.LocalName
            if ($element -eq 'Setter' -and $property -eq 'Value') {
                $property = $node.GetAttribute('Property')
                $element = $node.ParentNode.GetAttribute('Selector')
            }
            if ($property -match $visual) {
                Test-VisualValue $file.BaseName $element $property $attribute.Value
            }
        }
    }
}
if ($errorsFound.Count) {
    throw "Use a scoped token or document a specific layout contract:`n$($errorsFound -join [Environment]::NewLine)"
}
Write-Host "PASS GalleryKit visual token checks in $($files.Count) AXAML files"
