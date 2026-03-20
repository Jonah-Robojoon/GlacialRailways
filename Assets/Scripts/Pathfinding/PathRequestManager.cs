using UnityEngine;
using System.Collections.Generic;
using System;

public class PathRequestManager : MonoBehaviour
{
    Queue<PathRequest> pathRequestQueue = new Queue<PathRequest>();
    PathRequest currentPathRequest;

    static PathRequestManager instance;
    Pathfinding pathfinding;

    bool isProcessingPath;

    private void Awake()
    {
        instance = this;
        pathfinding = GetComponent<Pathfinding>();
    }

    public static void RequestPath(Vector3 pathStart, float startExitAngle, Vector3 pathEnd, float endEntryAngle, Action<Vector3[], bool> callback)
    {
        PathRequest newRequest = new PathRequest(pathStart, startExitAngle, pathEnd, endEntryAngle, callback);
        instance.pathRequestQueue.Enqueue(newRequest);
        instance.TryProcessNext();
    }

    void TryProcessNext()
    {
        if (!isProcessingPath && pathRequestQueue.Count > 0)
        {

            currentPathRequest = pathRequestQueue.Dequeue();
            isProcessingPath = true;

            pathfinding.StartFindPath(currentPathRequest.pathStart, currentPathRequest.startExitAngle, currentPathRequest.pathEnd, currentPathRequest.endEntryAngle);
        }
    }

    public void FinishedProcessingPath(Vector3[] path, bool success)
    {
        currentPathRequest.callback(path, success);
        isProcessingPath = false;
        TryProcessNext();
    }


    struct PathRequest
    {
        public Vector3 pathStart;
        public float startExitAngle;
        public Vector3 pathEnd;
        public float endEntryAngle;
        public Action<Vector3[], bool> callback;
        public PathRequest(Vector3 _start, float _startExitAngle, Vector3 _end, float _endEntryAngle, Action<Vector3[], bool> _callback)
        {
            pathStart = _start;
            startExitAngle = _startExitAngle;
            pathEnd = _end;
            endEntryAngle = _endEntryAngle;
            callback = _callback;
        }
    }
}