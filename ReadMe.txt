##UniversalEncryptionService

#  EncryptionKey (powershell)
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
[Convert]::ToBase64String($bytes)


5IUxeTRjQ9t8Gfw2WsQc7d+qurLo3pKIz/II+kaQrLA=


# Env. 
dotnet user-secrets init
dotnet user-secrets set "EncryptionKey" "5IUxeTRjQ9t8Gfw2WsQc7d+qurLo3pKIz/II+kaQrLA="
