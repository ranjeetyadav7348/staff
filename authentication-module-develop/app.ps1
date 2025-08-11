# Set required environment variables
$env:ConnectionString_AuthenticationDb = "Server=localhost;Database=AuthenticationDb;Persist Security Info=True;Uid=sa;Pwd=Your_password123;"
$env:DispatchSecret = "adsljhkjhadfh564asdfasdasdf123asa67sdfkjhfk45ajshd"
$env:LocalIP = "127.0.0.1"
$env:AuthModuleExternalPort = "5001"
$env:CallsModuleExternalPort = "5006"
$env:ChatModuleExternalPort = "5007"
$env:KeysModuleExternalPort = "5009"
$env:DeliveryModuleExternalPort = "5004"
$env:LocationModuleExternalPort = "5010"
$env:MediaModuleExternalPort = "5008"

# Run the authentication module
# If you want to run the published DLL, uncomment the next line and comment the dotnet run line
# dotnet AuthenticationModule.dll

dotnet run 