#!/bin/bash
# Installs My Medical Database on this Mac.
#
# In Terminal, go to the unzipped My-Medical-Database-Mac folder and run:
#     bash install-on-mac.sh
#
# The app was built on Windows, so this finishes it here: it marks the program as runnable,
# makes the app icon, signs it for this Mac only (Apple Silicon Macs refuse unsigned programs),
# clears the "downloaded from the internet" flag, and copies it to Applications.
# Your records are never touched: they live in ~/Library/Application Support/MyMedicalDatabase.

set -e
cd "$(dirname "$0")"

APP_NAME="My Medical Database.app"
EXE="MyMedicalDatabase"

# Apple Silicon (M1/M2/M3/M4...) or Intel
if [ "$(uname -m)" = "arm64" ]; then
    SRC="arm64/$APP_NAME"
    echo "Apple Silicon Mac"
else
    SRC="x64/$APP_NAME"
    echo "Intel Mac"
fi

if [ ! -d "$SRC" ]; then
    echo "Can't find $SRC - run this from inside the unzipped My-Medical-Database-Mac folder."
    exit 1
fi

WORK="$(mktemp -d)"
cp -R "$SRC" "$WORK/"
APP="$WORK/$APP_NAME"

echo "Preparing the app..."
chmod -R u+rwX "$APP"
chmod +x "$APP/Contents/MacOS/$EXE"

# app icon (.icns) from the PNG
if [ -f "$APP/Contents/Resources/AppIcon.png" ]; then
    sips -s format icns "$APP/Contents/Resources/AppIcon.png" --out "$APP/Contents/Resources/AppIcon.icns" >/dev/null
    rm "$APP/Contents/Resources/AppIcon.png"
fi

xattr -cr "$APP"

echo "Signing for this Mac..."
# sign every file in Contents/MacOS first - macOS counts the .NET .dll files and the
# encryption library (libe_sqlite3.dylib) as code
find "$APP/Contents/MacOS" -type f ! -name "$EXE" -exec codesign --force --sign - {} \;
codesign --force --sign - "$APP/Contents/MacOS/$EXE"
codesign --force --sign - "$APP"

# copy to Applications (or your own Applications folder if that isn't allowed)
DEST="/Applications"
if [ ! -w "$DEST" ]; then
    DEST="$HOME/Applications"
    mkdir -p "$DEST"
fi
rm -rf "$DEST/$APP_NAME"
cp -R "$APP" "$DEST/"
rm -rf "$WORK"

echo ""
echo "Installed: $DEST/$APP_NAME"
echo "Starting it now."
open "$DEST/$APP_NAME"
