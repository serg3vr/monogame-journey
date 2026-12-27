#!/usr/bin/env bash
set -euo pipefail

NAME="${1:?Usage: $0 <ProjectName>}"
ROOT_DIR="$(cd "$(dirname "$0")" && pwd)"
PROJECT_DIR="$ROOT_DIR/$NAME"
SRC_DIR="$PROJECT_DIR/$NAME"
TEMPLATE_DIR="$ROOT_DIR/_template"

if [ -d "$PROJECT_DIR" ]; then
  echo "Error: Directory '$PROJECT_DIR' already exists."
  exit 1
fi

if [ ! -d "$TEMPLATE_DIR" ]; then
  echo "Error: '_template/' not found next to this script ($ROOT_DIR)."
  exit 1
fi

if ! [[ "$NAME" =~ ^[A-Za-z_][A-Za-z0-9_]*$ ]]; then
  echo "Error: '$NAME' is not a valid C# project name (letters, digits and _ only)."
  exit 1
fi

echo "🎮 Creating MonoGame cross-platform desktop project: $NAME"

dotnet new mgdesktopgl -o "$SRC_DIR" -n "$NAME"

# --- Mini-engine (Core/) seeded from _template/, the most evolved version ---
cp -r "$TEMPLATE_DIR/Core" "$SRC_DIR/Core"
mkdir -p "$SRC_DIR/Scenes" "$SRC_DIR/GameObjects"
cp "$TEMPLATE_DIR/Game1.cs" "$SRC_DIR/Game1.cs"
cp "$TEMPLATE_DIR/Scenes/GameScene.cs" "$SRC_DIR/Scenes/GameScene.cs"

# --- Standard fonts + Content.mgcb entries ---
mkdir -p "$SRC_DIR/Content/fonts"
cp "$TEMPLATE_DIR/fonts/"*.spritefont "$SRC_DIR/Content/fonts/"

shopt -s nullglob
for font in "$TEMPLATE_DIR/fonts/"*.spritefont; do
  fname="$(basename "$font")"
  cat >> "$SRC_DIR/Content/Content.mgcb" <<ENTRY

#begin fonts/$fname
/importer:FontDescriptionImporter
/processor:FontDescriptionProcessor
/processorParam:PremultiplyAlpha=True
/processorParam:TextureFormat=Compressed
/build:fonts/$fname
ENTRY
done
shopt -u nullglob

# --- Namespace: __PROJECT_NAME__ -> $NAME ---
find "$SRC_DIR/Core" "$SRC_DIR/Scenes" -type f -name '*.cs' -exec sed -i "s/__PROJECT_NAME__/$NAME/g" {} +
sed -i "s/__PROJECT_NAME__/$NAME/g" "$SRC_DIR/Game1.cs"

if grep -rq "__PROJECT_NAME__" "$SRC_DIR" --include='*.cs'; then
  echo "Error: leftover __PROJECT_NAME__ tokens in $SRC_DIR"
  exit 1
fi

# --- Solution + editor config ---
cat > "$PROJECT_DIR/$NAME.slnx" <<SLNX
<Solution>
  <Project Path="$NAME/$NAME.csproj" />
</Solution>
SLNX

cat > "$PROJECT_DIR/.editorconfig" <<SLNX
[*.cs]
csharp_new_line_before_open_brace = methods, properties, accessors, types
csharp_new_line_before_for = false
csharp_new_line_before_else = false
csharp_new_line_before_catch = false
csharp_new_line_before_finally = false
SLNX

# --- run.sh ---
cat > "$PROJECT_DIR/run.sh" <<SLNX
#!/usr/bin/env bash

set -euo pipefail

SCRIPT_DIR="\$(cd -- "\$(dirname -- "\${BASH_SOURCE[0]}")" && pwd)"
cd "\$SCRIPT_DIR/$NAME"

dotnet run --project "$NAME.csproj" "\$@"
SLNX
chmod +x "$PROJECT_DIR/run.sh"

echo ""
echo "✅ Project '$NAME' created at: $PROJECT_DIR"
echo ""
echo "Engine seeded from _template/: Scene, SceneManager, Sprite (rotation + debug bounds), Button, Panel, Text, Globals."
echo "Scenes/GameScene.cs is a working stub: replace it with your game."
echo ""
echo "To run:"
echo "  cd $NAME && dotnet run --project $NAME   (or: ./run.sh)"
