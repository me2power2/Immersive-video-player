using UnityEngine;

public enum VideoProjection
{
    Video360,
    Video270
}

public static class VideoSession
{
    public static string VideoPath;
    public static VideoProjection Projection = VideoProjection.Video360;

    public static bool Loop = false;
}
