#!/bin/bash
# Builds the bundle Google Play takes, signed with the upload key, and an APK
# signed the same way for trying it on a device first.
#
#   CC_ANDROID_SIGNING=<folder> src/ClassicaCodex.Android/Tools/release.sh
#
# The folder is kept outside the repository and holds upload-key.p12, with the
# key under the name "upload", and its password in upload-key-password.txt. The
# build is told the name of a variable that holds it, so it is never on a command
# line. Naming the file instead fails: apksigner, given one file for both the
# store and the key, wants a line for each.
set -euo pipefail

: "${CC_ANDROID_SIGNING:?Set it to the folder that holds the upload key.}"
cd "$(dirname "$0")/../../.."

export DOTNET_ROOT="$HOME/.dotnet-mobile" DOTNET_MULTILEVEL_LOOKUP=0
export PATH="$DOTNET_ROOT:$PATH"
export CC_UPLOAD_PASSWORD="$(cat "$CC_ANDROID_SIGNING/upload-key-password.txt")"

project=src/ClassicaCodex.Android
sdk="${ANDROID_HOME:-$HOME/Library/Android/sdk}"
version=$(sed -n 's/.*<ApplicationDisplayVersion>\(.*\)<.*/\1/p' $project/ClassicaCodex.Android.csproj)
number=$(sed -n 's/.*<ApplicationVersion>\(.*\)<.*/\1/p' $project/ClassicaCodex.Android.csproj)
out=release/android
name="ClassicaCodex-$version-$number"

# Built from nothing, so that nothing of a development build is in it.
built=$project/bin/Upload
rm -rf "$built" "$project/obj/Release"
mkdir -p "$out"

dotnet publish $project -c Release -o "$built" \
    -p:AndroidPackageFormat=aab \
    -p:AndroidSdkDirectory="$sdk" -p:JavaSdkDirectory="$(/usr/libexec/java_home)" \
    -p:AndroidKeyStore=true \
    -p:AndroidSigningKeyStore="$CC_ANDROID_SIGNING/upload-key.p12" \
    -p:AndroidSigningKeyAlias=upload \
    -p:AndroidSigningStorePass=env:CC_UPLOAD_PASSWORD \
    -p:AndroidSigningKeyPass=env:CC_UPLOAD_PASSWORD

cp "$built"/*-Signed.aab "$out/$name.aab"
cp "$built"/*-Signed.apk "$out/$name.apk"
ls -l "$out/$name".*
shasum -a 256 "$out/$name".*
