import { Link } from "react-router-dom";
import { navbarStyles } from "../../styles/layout";

export default function Navbar() {
  return (
    <nav style={navbarStyles.nav}>
      <div style={navbarStyles.container}>
        <Link to="/" style={navbarStyles.brand}>
          🎓 EduManage
        </Link>
        <div style={navbarStyles.links}>
          <Link to="/" style={navbarStyles.link}>
            Dashboard
          </Link>
          <Link to="/estudiantes" style={navbarStyles.link}>
            Estudiantes
          </Link>
          <Link to="/sincronizacion" style={navbarStyles.link}>
            Sincronización
          </Link>
        </div>
      </div>
    </nav>
  );
}
