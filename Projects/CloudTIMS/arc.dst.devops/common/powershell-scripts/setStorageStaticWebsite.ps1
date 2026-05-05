param (
    [string]$IndexDocument = 'index.html',
    [string]$ErrorDocument404Path = '404.html',
    [string]$StorageAccountName = 'aeu1pectld1sadata1',
    [validateset('Enabled', 'Disabled')]
    [string]$StaticWebsiteState = 'Enabled'
)

function Get-StaticWebSiteState
{
    param (
        [string]$StorageAccountName
    )
    try
    {
        $t = Get-AzAccessToken -ResourceTypeName Storage -ErrorAction Stop
        $uri = "https://$StorageAccountName.blob.core.windows.net/?restype=service&comp=properties"
        $method = 'GET'
        $headers = @{
            Authorization  = "$($t.Type) $($t.Token)"
            'x-ms-date'    = [datetime]::UtcNow.ToString('R')
            'x-ms-version' = '2019-12-12'
            ContentType    = 'application/xml'
            ErrorAction    = 'Stop'
            Verbose        = $true
        }
        Write-Host "Requesting current static website state [$StorageAccountName]"
        [xml]$current = (Invoke-RestMethod -Uri $uri -Method $method -Headers $headers) -replace '.+<?xml', '<?xml' # remove BOM

        $StateLookup = @{
            'true'  = 'Enabled'
            'false' = 'Disabled'
        }
        return $StateLookup[$current.StorageServiceProperties.StaticWebsite.Enabled]
    }
    Catch
    {
        Write-Error "Error getting current static website state: $_"
        return
    }
}

$currentStaticWebsiteState = Get-StaticWebSiteState -StorageAccountName $StorageAccountName

if ($currentStaticWebsiteState -eq $StaticWebsiteState)
{
    $SkipSet = '1'
    $finalStaticWebsiteState = $currentStaticWebsiteState
    Write-Host "Static website state is already [$StaticWebsiteState]"
}
else 
{
    $SkipSet = '0'
    try
    {
        Write-Host "Settings Static website state to [$StaticWebsiteState]"
        $ctx = New-AzStorageContext -StorageAccountName $StorageAccountName -ErrorAction Stop
        switch ($StaticWebsiteState)
        {
            'Enabled'
            {
                Enable-AzStorageStaticWebsite -Context $ctx -IndexDocument $IndexDocument -ErrorDocument404Path $ErrorDocument404Path
            }
            'Disabled'
            {
                Disable-AzStorageStaticWebsite -Context $ctx
            }
        }
        $finalStaticWebsiteState = Get-StaticWebSiteState -StorageAccountName $StorageAccountName
        Write-Host "Static website state is now [$finalStaticWebsiteState]"
    }
    Catch
    {
        Write-Error "Error setting static website state to [$StaticWebsiteState]: $_"
        return
    }
}

$DeploymentScriptOutputs = @{}
$DeploymentScriptOutputs['SkipSet'] = $SkipSet
$DeploymentScriptOutputs['StaticWebsiteState'] = $finalStaticWebsiteState