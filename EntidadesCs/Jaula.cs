namespace EntidadesCs
{
	public class Jaula
	{
		private Loro _loro;
		private List<Cotorra> _cotorras;
		public Jaula()
		{
			Nombre = "";
			_cotorras = new();
		}
		public String Nombre { get; set; }
		public Loro Loro { get => _loro; set => _loro = value; }
		public void AddCotorra(Cotorra cotorra)
		{
			if (_cotorras.Count < 3)
				_cotorras.Add(cotorra);
		}
		public List<Cotorra> GetCotorras() => _cotorras;
		public void RemoveCotorra(Cotorra cotorra)
		{
			_cotorras.Remove(cotorra);
		}
		public override string ToString()
		{
			return "Jaula: " + Nombre;
		}
	}
}
