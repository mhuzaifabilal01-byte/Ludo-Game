using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class PathObjects : MonoBehaviour
{
    public PathPoint[] commonPathPoint;
    public PathPoint[] redPathPoint;
    public PathPoint[] greenPathPoint;
    public PathPoint[] bluePathPoint;
    public PathPoint[] yellowPathPoint;
    public PathPoint[] basePath;
    [Header("Scales and Position Difference")]
    public float[] scale;
    public float[] positionDifference;
}
