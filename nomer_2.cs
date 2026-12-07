public interface IPoolable
{
    bool IsActive { get; }
    void Activate();
    void Deactivate();
    void Reset();
}

public class ObjectPool<T> where T : class, IPoolable, new()
{
    // поля:
    private T[] _objects;
    private int _poolSize;

    // конструктор:
    public ObjectPool(int size)
    {
        if (size < 1)
            throw new ArgumentException("Размер пула не может быть меньше 1", nameof(size));

        _poolSize = size;
        _objects = new T[_poolSize];

        for (int i = 0; i < _poolSize; i++)
        {
            _objects[i] = new T();
            _objects[i].Deactivate();
        }
    }

    // методы:

    // set нету, так как readonly
    public int ActiveCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < _poolSize; i++)
            {
                if (_objects[i].IsActive)
                {
                    count++;
                }
            }
            return count;
        }
    }

    public int AvailableCount => _poolSize - ActiveCount; // size состоит из активных и неактивных

    public T? Get()
    {
        for (int i = 0; i < _poolSize; i++)
        {
            if (!_objects[i].IsActive)
            {
                _objects[i].Reset();
                _objects[i].Activate();
                return _objects[i];
            }
        }

        return null;
    }

    public void Return(T obj)
    {
        if (obj == null)
            throw new ArgumentException("Объект не из этого пула", nameof(obj));

        bool found = false; // флаг
        for (int i = 0; i < _poolSize; i++)
        {
            if (ReferenceEquals(_objects[i], obj))
            {
                found = true;
                break;
            }
        }

        if (!found)
            throw new ArgumentException("Объект не из этого пула", nameof(obj));

        obj.Deactivate();
    }

    public void ReturnAll()
    {
        for (int i = 0; i < _poolSize; i++)
        {
            _objects[i].Deactivate();
        }
    }
}

// классы для теста:
public class Bullet : IPoolable
{
    public bool IsActive { get; private set; }
    public float X { get; set; }
    public float Y { get; set; }
    public float Damage { get; set; }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Reset()
    {
        X = 0;
        Y = 0;
        Damage = 0;
    }

    public void Setup(float x, float y, float damage)
    {
        X = x;
        Y = y;
        Damage = damage;
    }

    public override string ToString()
    {
        return $"Bullet({X}, {Y}) dmg={Damage} [active={IsActive}]";
    }
}

public class ParticleEffect : IPoolable
{
    public bool IsActive { get; private set; }
    public string EffectName { get; set; } = "";
    public float Duration { get; set; }
    public float TimeAlive { get; set; }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Reset()
    {
        EffectName = "";
        Duration = 0;
        TimeAlive = 0;
    }

    public void Setup(string name, float duration)
    {
        EffectName = name;
        Duration = duration;
    }

    public override string ToString()
    {
        return $"Particle '{EffectName}' dur={Duration} alive={TimeAlive} [active={IsActive}]";
    }
}

