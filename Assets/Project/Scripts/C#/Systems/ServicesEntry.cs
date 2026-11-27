using System;
using System.Collections.Generic;
using UnityEngine;

public class ServicesEntry : MonoBehaviour
{
    public static ServicesEntry Instance { get; private set; }

    [SerializeField] private ServicesConfig servicesConfig;

    private int[] TopologicalSort(bool[,] graph)
    {
        int n = graph.GetLength(0);

        int[] inDegree = new int[n];
        for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) if (graph[i, j]) inDegree[i]++;

        Queue<int> ready = new Queue<int>();
        for (int i = 0; i < n; i++) if (inDegree[i] == 0) ready.Enqueue(i);

        int[] order = new int[n];
        int count = 0;

        while (ready.Count > 0)
        {
            int node = ready.Dequeue();
            order[count++] = node;

            for (int i = 0; i < n; i++) if (graph[i, node] && --inDegree[i] == 0) ready.Enqueue(i);
        }

        if (count < n) return null;

        return order;
    }

    private void LoadAll()
    {
        IService[] need = servicesConfig.Get();

        var presented = new Dictionary<Type, int>();
        for (int i = 0; i < need.Length; i++)
        {
            if (presented.ContainsKey(need[i].Realizes()))
            {
                Debug.LogError($"[ServicesEntry] There are already interface realization {need[i].Realizes().Name}: {need[presented[need[i].Realizes()]].GetType().Name}!");
                return;
            }
            presented.Add(need[i].Realizes(), i);
        }

        for (int i = 0; i < need.Length; i++)
        {
            foreach (Type t in need[i].WhatINeed())
            {
                if (t == need[i].Realizes())
                {
                    Debug.LogError($"[ServicesEntry] The realization {need[i].GetType().Name} needs itself!");
                    return;
                }
                if (!presented.ContainsKey(t))
                {
                    Debug.LogError($"[ServicesEntry] {need[i].GetType().Name} need {t.Name}, but they are not registered!");
                    return;
                }
            }
        }

        int n = need.Length;
        bool[,] graph = new bool[n, n];
        for (int i = 0; i < n; i++) foreach (Type t in need[i].WhatINeed()) graph[i, presented[t]] = true;

        int[] initOrder = TopologicalSort(graph);
        if (initOrder == null)
        {
            Debug.LogError("[ServicesEntry] Problem with the dependecies cycle.");
            return;
        }

        foreach (int index in initOrder)
        {
            IService service = need[index];
            Type[] deps = service.WhatINeed();
            var args = new object[deps.Length];
            for (int x = 0; x < deps.Length; x++)
                args[x] = need[presented[deps[x]]];

            service.Init(args);
            Services.Register(service);
        }

        print($"[ServicesEntry] Completed successfully. {presented.Keys.Count} services are registered.");
    }

    private void Awake()
    {
        if (Instance != null && this != Instance)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        LoadAll();

        DontDestroyOnLoad(gameObject);
    }

    private void OnDisable()
    {
        Services.Clear();
    }
}
