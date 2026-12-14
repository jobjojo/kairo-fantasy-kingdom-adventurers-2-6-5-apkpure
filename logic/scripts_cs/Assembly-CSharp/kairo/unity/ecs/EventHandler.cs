namespace kairo.unity.ecs;

public delegate void EventHandler<T>(T e);
public delegate void EventHandler<T1, T2>(T1 e1, T2 e2);
