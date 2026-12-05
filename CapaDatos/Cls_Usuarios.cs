using System;
using System.Collections.Generic;
using System.Linq;

namespace bancouh1.CapaDatos
{
    public class Cls_Usuarios
    {
        private int usuarioID;
        private string nombre;
        private string correoElectronico;
        private string telefono;

        public int UsuarioID
        {
            get { return usuarioID; }
            set { usuarioID = value; }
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

        public string Telefono
        {
            get { return telefono; }
            set { telefono = value; }
        }

        public Cls_Usuarios()
        {
        }

        public Cls_Usuarios(int usuarioID, string nombre, string correoElectronico, string telefono)
        {
            this.usuarioID = usuarioID;
            this.nombre = nombre;
            this.correoElectronico = correoElectronico;
            this.telefono = telefono;
        }
    }
}