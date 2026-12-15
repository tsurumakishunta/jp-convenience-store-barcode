$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'Tests.csproj'
dotnet run --project $project --configuration Release
if ($LASTEXITCODE -ne 0) {
    throw "バーコードの検証に失敗しました（終了コード $LASTEXITCODE）。"
}
