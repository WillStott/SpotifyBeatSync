using DotNetEnv;
using BeatSync.Spotify;

Env.Load();

var auth = new SpotifyAuth();

auth.Login();