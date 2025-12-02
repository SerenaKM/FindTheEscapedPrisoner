using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindTheEscapedPrisoner
{
    public class Prisoner
    {
        //########################
        // Instance variables

        private bool _visible;

        //########################
        // Constructor

        public Prisoner(bool visible)
        {
            _visible = visible;
        }

        //#########################
        // Properties

        /// <summary>
        /// Whether prisoner is visible or hidden
        /// </summary>
        public bool Visible
        {
            get { return _visible; }
            set { _visible = value; }
        }
    }
}
