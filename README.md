# 局域网音乐播放器

基于 .NET 10 Blazor Server 的单页音乐播放器。服务器读取 `appsettings.json` 中 `MusicPath` 指定目录（包括子目录），手机浏览器通过局域网播放其中的音乐文件。

## 配置和运行

1. 在 `appsettings.json` 中设置音乐目录，例如：

   ```json
   "MusicPath": "D:\\Media\\Music"
   ```

2. 在 Windows 服务器安装 .NET 10 ASP.NET Core Runtime，然后在项目目录运行：

   ```powershell
   dotnet run
   ```

   默认监听 `http://0.0.0.0:8080`。也可以通过 `ASPNETCORE_URLS` 环境变量更改监听地址和端口。

3. 在 Windows 防火墙中允许入站 TCP 8080（或你配置的端口），手机连接同一局域网后访问：

   ```text
   http://<服务器局域网IP>:8080
   ```

   可用 `ipconfig` 查看服务器的局域网 IPv4 地址。

## 发布

在项目目录执行：

```powershell
dotnet publish -c Release -o .\publish
```

将发布目录复制到服务器，确保 `appsettings.json` 中的 `MusicPath` 在服务器上有效，并使用 `dotnet LanMusicPlayer.dll` 启动。流媒体接口支持 HTTP Range，手机播放器可拖动进度条。

支持的文件扩展名：MP3、M4A、AAC、FLAC、WAV、OGG、OGA、OPUS、WMA。实际播放能力取决于手机浏览器支持的音频编码格式。
