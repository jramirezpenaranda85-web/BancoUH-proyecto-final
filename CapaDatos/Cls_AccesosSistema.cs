using System;
using System.Collections.Generic;
using System.Linq;

namespace bancouh1.CapaDatos
{
    public class Cls_AccesosSistema
    {
        private int accesoID;
        private string nombre;
        private string correoElectronico;
        private string contrasenaHash;

        public int AccesoID
        {
            get { return accesoID; }
            set { accesoID = value; }
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string CorreoElectronico
        {
            get { return correoElectronico; }
            set { correoElectronico = value; }
        }

        public string ContrasenaHash
        {
            get { return contrasenaHash; }
            set { contrasenaHash = value; }
        }

        public Cls_AccesosSistema()
        {
        }

        public Cls_AccesosSistema(int accesoID, string nombre, string correoElectronico, string contrasenaHash)
        {
            this.accesoID = accesoID;
            this.nombre = nombre;
            this.correoElectronico = correoElectronico;
            this.contrasenaHash = contrasenaHash;
        }
    }
}