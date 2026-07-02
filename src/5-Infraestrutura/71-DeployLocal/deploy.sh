#!/bin/bash
dotnet publish -c Release -o ./publish
dotnet ./publish/DeployLocal.dll
