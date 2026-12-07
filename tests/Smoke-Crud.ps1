param(
    [Parameter(Mandatory)]
    [uri] $BaseUrl,
    [Parameter(Mandatory)]
    [switch] $DisposableDatabase
)

$ErrorActionPreference = 'Stop'
if (-not $DisposableDatabase -or -not $BaseUrl.IsLoopback) {
    throw 'Test için yalnızca loopback üzerinde çalışan ve atılabilir veritabanı kullanan uygulamayı seçin.'
}

Add-Type -AssemblyName System.Net.Http
$handler = [System.Net.Http.HttpClientHandler]::new()
$handler.AllowAutoRedirect = $false
$client = [System.Net.Http.HttpClient]::new($handler)
$client.BaseAddress = $BaseUrl

function Invoke-TestRequest {
    param([string] $Path, [hashtable] $Fields, [int] $Expected = 200)
    $response = $null
    $content = $null
    try {
        if ($null -eq $Fields) {
            $response = $client.GetAsync($Path).GetAwaiter().GetResult()
        } else {
            $pairs = [System.Collections.Generic.Dictionary[string,string]]::new()
            foreach ($key in $Fields.Keys) { $pairs.Add($key, [string]$Fields[$key]) }
            $content = [System.Net.Http.FormUrlEncodedContent]::new($pairs)
            $response = $client.PostAsync($Path, $content).GetAwaiter().GetResult()
        }

        $actual = [int]$response.StatusCode
        if ($actual -ne $Expected) { throw "$Path HTTP $actual, beklenen $Expected." }
        [pscustomobject]@{
            Body = $response.Content.ReadAsStringAsync().GetAwaiter().GetResult()
            Location = $response.Headers.Location
        }
    } finally {
        if ($null -ne $response) { $response.Dispose() }
        if ($null -ne $content) { $content.Dispose() }
    }
}

function Submit-TestForm {
    param([string] $Path, [hashtable] $Fields, [int] $Expected = 302)
    $page = Invoke-TestRequest $Path
    $match = [regex]::Match($page.Body, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"')
    if (-not $match.Success) { throw "$Path form doğrulama belirteci yok." }
    $Fields['__RequestVerificationToken'] = [Net.WebUtility]::HtmlDecode($match.Groups[1].Value)
    Invoke-TestRequest $Path $Fields $Expected
}

function Assert-PageContains {
    param($Page, [string] $ExpectedText)
    $decoded = [Net.WebUtility]::HtmlDecode($Page.Body)
    if (-not $decoded.Contains($ExpectedText)) { throw "Beklenen ekran metni bulunamadı: $ExpectedText" }
}

try {
    $suffix = [guid]::NewGuid().ToString('N').Substring(0, 8)
    $email = "test-$suffix@example.invalid"
    $plate = "TEST$($suffix.ToUpperInvariant())"
    Assert-PageContains (Invoke-TestRequest '/') 'Servis yönetimi'
    Assert-PageContains (Invoke-TestRequest '/css/site.css') '.table-wrap'
    Assert-PageContains (Invoke-TestRequest '/Customers') 'Demo'
    Assert-PageContains (Invoke-TestRequest '/Vehicles') 'DEMO360'
    $null = Invoke-TestRequest '/Customers/Create' @{ FirstName = 'Smoke' } 400

    Assert-PageContains (Submit-TestForm '/Customers/Create' @{ FirstName = ''; LastName = 'Smoke' } 200) 'Ad zorunludur.'
    $customer = Submit-TestForm '/Customers/Create' @{ FirstName = 'Smoke'; LastName = $suffix; Email = $email }
    if ([string]$customer.Location -notmatch '/Customers/Details/(\d+)$') { throw 'Müşteri detay yönlendirmesi bulunamadı.' }
    $customerId = $Matches[1]
    Assert-PageContains (Invoke-TestRequest "/Customers/Details/$customerId") $email
    $null = Submit-TestForm "/Customers/Edit/$customerId" @{ FirstName = 'Updated'; LastName = $suffix; Email = $email }
    Assert-PageContains (Invoke-TestRequest '/Customers') "Updated $suffix"
    Assert-PageContains (Submit-TestForm '/Customers/Create' @{ FirstName = 'Duplicate'; LastName = 'Smoke'; Email = $email.ToUpperInvariant() } 200) 'Bu e-posta adresi başka bir müşteride kayıtlı.'

    Assert-PageContains (Submit-TestForm '/Vehicles/Create' @{ CustomerId = $customerId; LicensePlate = 'A-'; Make = 'Smoke'; Model = 'Model'; ModelYear = 2024 } 200) 'Plakayı boşluksuz'
    $vehicle = Submit-TestForm '/Vehicles/Create' @{ CustomerId = $customerId; LicensePlate = $plate.ToLowerInvariant(); Make = 'Smoke'; Model = 'Model'; ModelYear = 2024 }
    if ([string]$vehicle.Location -notmatch '/Vehicles/Details/(\d+)$') { throw 'Araç detay yönlendirmesi bulunamadı.' }
    $vehicleId = $Matches[1]
    Assert-PageContains (Invoke-TestRequest "/Vehicles/Details/$vehicleId") "Updated $suffix"
    Assert-PageContains (Invoke-TestRequest "/Customers/Details/$customerId") $plate
    $null = Submit-TestForm "/Vehicles/Edit/$vehicleId" @{ CustomerId = $customerId; LicensePlate = $plate; Make = 'Smoke'; Model = 'UpdatedModel'; ModelYear = 2025 }
    Assert-PageContains (Invoke-TestRequest '/Vehicles') 'UpdatedModel'
    Assert-PageContains (Submit-TestForm '/Vehicles/Create' @{ CustomerId = $customerId; LicensePlate = $plate; Make = 'Smoke'; Model = 'Model'; ModelYear = 2024 } 200) 'Bu plaka başka bir araçta kayıtlı.'
    Assert-PageContains (Submit-TestForm "/Customers/Delete/$customerId" @{} 409) 'Araç kaydı bulunan müşteri silinemez.'

    $seed = [regex]::Match((Invoke-TestRequest '/Vehicles').Body, 'href="/Vehicles/Details/(\d+)"[^>]*>DEMO360</a>')
    if (-not $seed.Success) { throw 'Randevusu olan sentetik araç bulunamadı.' }
    Assert-PageContains (Submit-TestForm "/Vehicles/Delete/$($seed.Groups[1].Value)" @{} 409) 'Randevu kaydı bulunan araç silinemez.'

    $null = Submit-TestForm "/Vehicles/Delete/$vehicleId" @{}
    $null = Invoke-TestRequest "/Vehicles/Details/$vehicleId" $null 404
    $null = Submit-TestForm "/Customers/Delete/$customerId" @{}
    $null = Invoke-TestRequest "/Customers/Details/$customerId" $null 404
    Write-Output 'HTTP CRUD, form doğrulaması, CSRF, benzersizlik ve ilişkili kayıt koruması doğrulandı.'
} finally {
    $client.Dispose()
}
