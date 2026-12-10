#!/usr/bin/env bash

config="Release"

dotnet restore

dotnet publish OSK.Toggle -c $config -o build $@ || exit 1

(
    cd ./build

    zip -r OSK.Toggle.zip ./*

    # Compute checksums
    sha256sum OSK.Toggle.zip > hashes.txt
)