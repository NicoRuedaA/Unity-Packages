# Unity Packages & Utilities (`com.nicorueda.tools`)

[![Unity](https://img.shields.io/badge/Unity-2021.3%2B-black?logo=unity)](https://unity.com/)
[![C#](https://img.shields.io/badge/C%23-10.0-purple?logo=csharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![UPM](https://img.shields.io/badge/UPM-v1.0.0-blue)](https://github.com/NicoRuedaA/Unity-Packages/releases)
[![License](https://img.shields.io/badge/License-MIT-green)](LICENSE)

A lightweight, production-ready **Unity Package Manager (UPM)** package providing thread-safe Singletons, Editor project bootstrapping tools, and a cross-platform `TextFileReader` component.

---

## 📦 What's Included

### 1. Singleton System (`Runtime/Singleton`)

Thread-safe Singleton implementations for Unity — covering both `MonoBehaviour` and pure C# classes, with explicit initialization lifecycle tracking (`None → Initializing → Initialized`) to prevent double initialization.

| Class | Use Case |
|---|---|
| `ISingleton` | Base interface enforcing consistent lifecycle (`InitializeSingleton`, `ClearSingleton`) |
| `Singleton<T>` | Pure C# thread-safe singleton with `syncRoot` locking (no `MonoBehaviour` dependency) |
| `MonoSingleton<T>` | Scene-scoped `MonoBehaviour` singleton, destroyed on scene change |
| `PersistentMonoSingleton<T>` | Global manager surviving scene loads (`DontDestroyOnLoad`) |

```csharp
using UnityCommunity.UnitySingleton;

public class GameManager : PersistentMonoSingleton<GameManager>
{
    protected override void OnInitialized()
    {
        Debug.Log("GameManager ready.");
    }
}

// Access from anywhere:
GameManager.Instance.DoSomething();
```

### 2. Editor Bootstrapping Tools (`Editor/`)

Editor-only assembly (`NicoRueda.Tools.Editor`) with menu shortcuts to bootstrap new Unity projects in seconds:

- **`Tools > Setup > Create Default Folders`** (`FolderSetup.cs`) — Creates `Assets/_Project/{Scripts,Art,Scenes,Prefabs}` and refreshes the AssetDatabase.
- **`Tools > Setup > Load New Manifest`** (`PackageInstaller.cs`) — Fetches a template `Packages/manifest.json` from a GitHub Gist and resolves UPM packages.
- **`Tools > Setup > Packages > ...`** (`ToolsMenu.cs`) — One-click UPM install for Input System, Post Processing, and Cinemachine.

### 3. Text File Reader (`Runtime/TextReader`)

`TextFileReader` (`NicoRueda.Tools`) parses any assigned `TextAsset` into non-empty lines across Windows (`\r\n`), macOS, and Linux (`\n`) line endings, updating live in the Inspector via `OnValidate` and exposing `IReadOnlyList<string> Lines`.

```csharp
using NicoRueda.Tools;

// Access parsed lines at runtime:
foreach (string line in textFileReader.Lines)
{
    Debug.Log(line);
}
```

---

## 🚀 Installation

### Option A — Via Unity Package Manager (Recommended)

In Unity: **`Window > Package Manager > + > Add package from git URL...`**

```text
https://github.com/NicoRuedaA/Unity-Packages.git#v1.0.0
```

Or add directly to your project's `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.nicorueda.tools": "https://github.com/NicoRuedaA/Unity-Packages.git#v1.0.0"
  }
}
```

### Option B — Samples

Once installed in Package Manager, open the **Samples** tab on **NicoRueda Unity Tools** to import the Singleton sample scripts.

---

## 🗂️ Package Structure

```text
Unity-Packages/
├── package.json                        # UPM manifest (com.nicorueda.tools)
├── LICENSE                             # MIT License
├── CHANGELOG.md
├── Runtime/
│   ├── NicoRueda.Tools.Runtime.asmdef
│   ├── Singleton/
│   │   ├── ISingleton.cs
│   │   ├── Singleton.cs
│   │   ├── MonoSingleton.cs
│   │   └── PersistentMonoSingleton.cs
│   └── TextReader/
│       └── TextFileReader.cs
├── Editor/
│   ├── NicoRueda.Tools.Editor.asmdef   # Editor-only platform constraint
│   ├── FolderSetup.cs
│   ├── PackageInstaller.cs
│   └── ToolsMenu.cs
├── Samples~/
│   └── SingletonSamples/
└── Tests/
    └── Editor/
        ├── NicoRueda.Tools.Tests.asmdef
        ├── SingletonTests.cs
        └── TextFileReaderTests.cs
```

---

## 📄 License

Distributed under the [MIT License](LICENSE).
