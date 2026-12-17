# ja-learner-webview

## Debug

```
npm run dev
```

谷歌翻译和网络请求都走 vite 代理，而不是 C# 的 HttpServer。

## 构建到 Release

```
npm run build
```

然后手动把 `/dist` 复制到隔壁 Release 目录。

或者直接运行 `build-and-copy-to-release.bat`。