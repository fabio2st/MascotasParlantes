namespace EntidadesCs
{
	public class Cotorra : Loro
	{
		private bool _estaEscuchando;
		public Cotorra() : base()
		{
			_estaEscuchando = true;
		}
		public byte EdadHumana
		{
			get
			{
				return (byte)(Edad * 2);
			}
		}
		public override void Escuchar(string frase)
		{
			if (_estaEscuchando)
			{
				base.Escuchar(frase);
			}
			_estaEscuchando = !_estaEscuchando;
		}
		public override string ToString()
		{
			return "Cotorra " + Nombre;
		}
	}
}
