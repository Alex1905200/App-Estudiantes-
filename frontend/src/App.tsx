import { BrowserRouter, Routes, Route } from "react-router-dom";
import Navbar from "./components/layout/Navbar";
import Dashboard from "./pages/Dashboard";
import Estudiantes from "./pages/Estudiantes";
import EstudianteDetalle from "./pages/EstudianteDetalle";
import Sincronizacion from "./pages/Sincronizacion";
import { appStyles } from "./styles/layout";

function App() {
  return (
    <BrowserRouter>
      <div style={appStyles.app}>
        <Navbar />
        <main style={appStyles.main}>
          <Routes>
            <Route path="/" element={<Dashboard />} />
            <Route path="/estudiantes" element={<Estudiantes />} />
            <Route path="/estudiantes/:id" element={<EstudianteDetalle />} />
            <Route path="/sincronizacion" element={<Sincronizacion />} />
          </Routes>
        </main>
      </div>
    </BrowserRouter>
  );
}

export default App;
