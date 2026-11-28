# CDPlayer.ini for SkyCD

Import the artist, album, and track names saved by the legacy Windows CD Player.

## Install and use

In SkyCD 3, open **Options → Plugins → Browse**, search for **CDPlayer.ini**, and install it. Restart SkyCD, then open the source file in SkyCD.

## Supported formats

- [Windows CD Player and its cdplayer.ini database](https://en.wikipedia.org/wiki/CD_Player_%28Windows%29)

## Run the tests

With the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source, run:

    dotnet test tests/SkyCD.Plugin.FileFormat.CDPlayer.Tests/SkyCD.Plugin.FileFormat.CDPlayer.Tests.csproj -c Release

## License

[MIT](LICENSE). See the [original SkyCD notice](NOTICE-SkyCD-BSD-2-Clause.txt) for the extracted code.
