namespace IlianthosHouses.Helpers
{
	public class AtomicBoolean
	{
		private bool _value;

		public AtomicBoolean(bool value)
		{
			_value = value;
		}

		public bool GetAndSet(bool value)
		{
            var initialValue = _value;
			lock (this)
			{
				_value = value;
			}
			return initialValue;
		}

		public void Set(bool value)
		{
			lock (this)
			{
				_value = value;
			}
		}

		public bool Get()
		{
			return _value;
		}
	}
}