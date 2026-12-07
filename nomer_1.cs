public class MyList<T>
{
    // поля:
    private T[] _buffer;
    private int _size;
    private int _capacity;

    // свойства:
    public int Size => _size;

    public int Capacity
    {
        get => _capacity;
        set
        {
            if (value < 1)
                throw new ArgumentException("Физический размер не может быть меньше 1", nameof(value));

            if (value == _capacity)
                return;
            // усекаем список до size, если он меньше value
            T[] newBuffer = new T[value];
            int elementsToCopy = Math.Min(_size, value);

            for (int i = 0; i < elementsToCopy; i++)
            {
                newBuffer[i] = _buffer[i];
            }

            _buffer = newBuffer;
            _capacity = value;

            if (_size > value)
            {
                _size = value;
            }
        }
    }

    // конструкторы:
    public MyList()
    {
        _capacity = 4;
        _size = 0;
        _buffer = new T[_capacity];
    }

    public MyList(int capacity)
    {
        if (capacity < 1)
            throw new ArgumentException("Физический размер не может быть меньше 1", nameof(capacity));

        _capacity = capacity;
        _size = 0;
        _buffer = new T[_capacity];
    }

    public MyList(int count, T defaultValue)
    {
        if (count < 0)
            throw new ArgumentException("Число не может быть отрицательным", nameof(count));

        _capacity = count;
        _size = count;
        _buffer = new T[_capacity];

        for (int i = 0; i < count; i++)
        {
            _buffer[i] = defaultValue;
        }
    }

    // индексатор:
    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _size)
                throw new IndexOutOfRangeException();

            return _buffer[index];
        }
        set
        {
            if (index < 0 || index >= _size)
                throw new IndexOutOfRangeException();

            _buffer[index] = value;
        }
    }

    // методы:
    public void Add(T element)
    {
        if (_size == _capacity)
        {
            ResizeBuffer();
        }

        // добавляем элемент в конец и увеличиваем индекс для нового конца
        _buffer[_size] = element;
        _size++;
    }

    public void Insert(int index, T element)
    {
        if (index < 0 || index > _size)
            throw new IndexOutOfRangeException();

        // если вставка в конец
        if (index == _size)
        {
            Add(element);
            return;
        }

        if (_size == _capacity)
        {
            ResizeBuffer();
        }

        for (int i = _size; i > index; i--)
        {
            _buffer[i] = _buffer[i - 1];
        }

        _buffer[index] = element;
        _size++;
    }

    public void Erase(int index)
    {
        if (index < 0 || index >= _size)
            throw new IndexOutOfRangeException();

        for (int i = index; i < _size - 1; i++)
        {
            _buffer[i] = _buffer[i + 1];
        }

        _size--;
        // ! - это разрешени на null
        _buffer[_size] = default!;
    }

    public bool Contains(T element)
    {
        // чтобы сократить код. Если неи иедекса, то и не содержится
        return IndexOf(element) != -1;
    }

    public int IndexOf(T element)
    {
        for (int i = 0; i < _size; i++)
        {
            // чтобы избежать ошиьки на пустом множестве
            if (element == null)
            {
                if (_buffer[i] == null)
                    return i;
            }
            else if (element.Equals(_buffer[i]))
            {
                return i;
            }
        }

        return -1;
    }

    public void Clear()
    {
        _size = 0;
        _capacity = 4;
        _buffer = new T[_capacity];
    }

    public void Reverse()
    {
        // индексы крайних елементов
        int left = 0;
        int right = _size - 1;

        while (left < right)
        {
            // dop вспомагательный елемент
            T dop = _buffer[left];
            _buffer[left] = _buffer[right];
            _buffer[right] = dop;

            left++;
            right--;
        }
    }

    public MyList<T> Filter(Predicate<T> condition)
    {
        MyList<T> result = new MyList<T>();

        for (int i = 0; i < _size; i++)
        {
            if (condition(_buffer[i]))
            {
                result.Add(_buffer[i]);
            }
        }

        return result;
    }

    // помагательный метод, так как чсто иеняем размер списка
    private void ResizeBuffer()
    {
        int newCapacity = _capacity == 0 ? 4 : _capacity * 2;
        T[] newBuffer = new T[newCapacity];

        for (int i = 0; i < _size; i++)
        {
            newBuffer[i] = _buffer[i];
        }

        _buffer = newBuffer;
        _capacity = newCapacity;
    }
}

