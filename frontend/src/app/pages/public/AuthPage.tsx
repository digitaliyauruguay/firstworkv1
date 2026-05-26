import { FormEvent, useState } from "react";
import { useLocation, useNavigate } from "react-router-dom";
import {
  Briefcase,
  User,
  Building2,
  AlertCircle,
  CheckCircle,
  LogIn,
  UserPlus,
} from "lucide-react";
import { Button } from "../../components/ui/Button";
import { Card } from "../../components/ui/Card";
import { Input } from "../../components/ui/Input";
import { Select } from "../../components/ui/Select";
import { Textarea } from "../../components/ui/textarea";
import { Alert, AlertDescription } from "../../components/ui/alert";

const API_BASE_URL = (import.meta as any).env.VITE_API_BASE_URL;

type PageMode =
  | "landing"
  | "login"
  | "register-select"
  | "register-worker"
  | "register-company";

const initialLoginForm = {
  email: "",
  contrasena: "",
};

const initialWorkerForm = {
  email: "",
  contrasena: "",
  fotoPerfilUrl: "",
  nombre: "",
  apellido: "",
  cedula: "",
  telefono: "",
  direccion: "",
  localidad: "",
  edad: "",
  disponibilidadHoraria: "Inmediata",
  experienciaPrevia: "",
  cartaPresentacion: "",
};

const initialCompanyForm = {
  email: "",
  contrasena: "",
  fotoPerfilUrl: "",
  nombreEmpresa: "",
  responsable: "",
  telefono: "",
  direccion: "",
  localidad: "",
  rut: "",
  descripcionEmpresa: "",
};

function obtenerMensajeBackend(data: any): string {
  return (
    data?.mensaje ||
    data?.message ||
    data?.error ||
    data?.detalle ||
    data?.detail ||
    data?.title ||
    ""
  );
}

function normalizarRol(data: any): "worker" | "company" | "admin" | null {
  const rawRol =
    data?.role ||
    data?.rol ||
    data?.tipoUsuario ||
    data?.discriminador ||
    data?.usuario?.role ||
    data?.usuario?.rol ||
    data?.usuario?.tipoUsuario ||
    data?.usuario?.discriminador ||
    "";

  const rol = String(rawRol).toLowerCase();

  if (rol.includes("trabajador") || rol.includes("worker")) return "worker";
  if (rol.includes("empresa") || rol.includes("company")) return "company";
  if (rol.includes("admin") || rol.includes("administrador")) return "admin";

  return null;
}

function parseResponse(response: Response) {
  return response.text().then((text) => {
    let data: any = null;

    if (text) {
      try {
        data = JSON.parse(text);
      } catch {
        data = { mensaje: text };
      }
    }

    if (!response.ok) {
      const mensajeBackend = obtenerMensajeBackend(data);
      throw new Error(mensajeBackend || `Error ${response.status}`);
    }

    return data;
  });
}

export function AuthPage() {
  const location = useLocation();
  const navigate = useNavigate();

  const params = new URLSearchParams(location.search);

  const initialMode: PageMode =
    params.get("role") === "company"
      ? "register-company"
      : params.get("role") === "worker"
        ? "register-worker"
        : "landing";

  const [mode, setMode] = useState<PageMode>(initialMode);
  const [loginForm, setLoginForm] = useState(initialLoginForm);
  const [workerForm, setWorkerForm] = useState(initialWorkerForm);
  const [companyForm, setCompanyForm] = useState(initialCompanyForm);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState<string | null>(null);

  const limpiarMensajes = () => {
    setError(null);
    setSuccess(null);
  };

  const guardarSesion = (data: any) => {
    if (data?.token) {
      localStorage.setItem("token", data.token);
    }

    if (data?.usuario) {
      localStorage.setItem("usuario", JSON.stringify(data.usuario));
    } else if (data) {
      localStorage.setItem("usuario", JSON.stringify(data));
    }
  };

  const redirigirPorRol = (data: any) => {
    const rol = normalizarRol(data);

    if (rol === "worker") navigate("/worker/dashboard");
    else if (rol === "company") navigate("/company/dashboard");
    else if (rol === "admin") navigate("/admin/dashboard");
    else navigate("/");
  };

  const handleLogin = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    limpiarMensajes();
    setLoading(true);

    const payload = {
      email: loginForm.email,
      contrasena: loginForm.contrasena,
    };

    fetch(`${API_BASE_URL}/api/Usuario/Login`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(payload),
    })
      .then(parseResponse)
      .then((data) => {
        guardarSesion(data);

        const mensajeBackend = obtenerMensajeBackend(data);
        if (mensajeBackend) setSuccess(mensajeBackend);

        setTimeout(() => {
          redirigirPorRol(data);
        }, mensajeBackend ? 700 : 0);
      })
      .catch((err) => {
        setError(err instanceof Error ? err.message : String(err));
      })
      .finally(() => {
        setLoading(false);
      });
  };

  const handleRegisterWorker = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    limpiarMensajes();
    setLoading(true);

    const payload = {
      email: workerForm.email,
      contrasena: workerForm.contrasena,
      fotoPerfilUrl: workerForm.fotoPerfilUrl,
      nombre: workerForm.nombre,
      apellido: workerForm.apellido,
      cedula: workerForm.cedula,
      telefono: workerForm.telefono,
      direccion: workerForm.direccion,
      localidad: workerForm.localidad,
      edad: workerForm.edad === "" ? 0 : Number(workerForm.edad),
      disponibilidadHoraria: workerForm.disponibilidadHoraria,
      experienciaPrevia: workerForm.experienciaPrevia,
      cartaPresentacion: workerForm.cartaPresentacion,
    };

    fetch(`${API_BASE_URL}/api/Usuario/RegistrarTrabajador`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(payload),
    })
      .then(parseResponse)
      .then((data) => {
        guardarSesion(data);

        const mensajeBackend = obtenerMensajeBackend(data);
        if (mensajeBackend) setSuccess(mensajeBackend);

        setTimeout(() => {
          navigate("/worker/dashboard");
        }, mensajeBackend ? 700 : 0);
      })
      .catch((err) => {
        setError(err instanceof Error ? err.message : String(err));
      })
      .finally(() => {
        setLoading(false);
      });
  };

  const handleRegisterCompany = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    limpiarMensajes();
    setLoading(true);

    const payload = {
      email: companyForm.email,
      contrasena: companyForm.contrasena,
      fotoPerfilUrl: companyForm.fotoPerfilUrl,
      nombreEmpresa: companyForm.nombreEmpresa,
      responsable: companyForm.responsable,
      telefono: companyForm.telefono,
      direccion: companyForm.direccion,
      localidad: companyForm.localidad,
      rut: companyForm.rut,
      descripcionEmpresa: companyForm.descripcionEmpresa,
    };

    fetch(`${API_BASE_URL}/api/Usuario/RegistrarEmpresa`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(payload),
    })
      .then(parseResponse)
      .then((data) => {
        guardarSesion(data);

        const mensajeBackend = obtenerMensajeBackend(data);
        if (mensajeBackend) setSuccess(mensajeBackend);

        setTimeout(() => {
          navigate("/company/dashboard");
        }, mensajeBackend ? 700 : 0);
      })
      .catch((err) => {
        setError(err instanceof Error ? err.message : String(err));
      })
      .finally(() => {
        setLoading(false);
      });
  };

  const Mensajes = () => (
    <>
      {error && (
        <Alert variant="destructive">
          <AlertCircle className="h-4 w-4" />
          <AlertDescription>{error}</AlertDescription>
        </Alert>
      )}

      {success && (
        <Alert>
          <CheckCircle className="h-4 w-4" />
          <AlertDescription>{success}</AlertDescription>
        </Alert>
      )}
    </>
  );

  if (mode === "landing") {
    return (
      <div className="min-h-screen py-20">
        <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="text-center mb-12">
            <div className="w-16 h-16 mx-auto mb-6 rounded-2xl bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center">
              <Briefcase className="w-8 h-8 text-white" />
            </div>

            <h1 className="text-4xl font-bold mb-4">Bienvenido a FirstWork</h1>

            <p className="text-lg text-muted-foreground">
              Iniciá sesión o creá tu cuenta como trabajador o empresa.
            </p>
          </div>

          <div className="grid md:grid-cols-2 gap-6 mb-8">
            <Card
              hover
              className="p-8 cursor-pointer border-2 border-transparent hover:border-accent-purple transition-all"
              onClick={() => {
                limpiarMensajes();
                setMode("login");
              }}
            >
              <div className="w-16 h-16 mx-auto mb-6 rounded-2xl bg-accent-purple/10 flex items-center justify-center">
                <LogIn className="w-8 h-8 text-accent-purple" />
              </div>

              <h2 className="text-2xl font-semibold mb-3 text-center">
                Iniciar sesión
              </h2>

              <p className="text-muted-foreground text-center mb-6">
                Accedé si ya tenés una cuenta creada.
              </p>

              <Button variant="outline" fullWidth size="lg">
                Iniciar sesión
              </Button>
            </Card>

            <Card
              hover
              className="p-8 cursor-pointer border-2 border-transparent hover:border-accent-pink transition-all"
              onClick={() => {
                limpiarMensajes();
                setMode("register-select");
              }}
            >
              <div className="w-16 h-16 mx-auto mb-6 rounded-2xl bg-accent-pink/10 flex items-center justify-center">
                <UserPlus className="w-8 h-8 text-accent-pink" />
              </div>

              <h2 className="text-2xl font-semibold mb-3 text-center">
                Crear cuenta
              </h2>

              <p className="text-muted-foreground text-center mb-6">
                Registrate como trabajador o como empresa.
              </p>

              <Button variant="outline" fullWidth size="lg">
                Crear cuenta
              </Button>
            </Card>
          </div>
        </div>
      </div>
    );
  }

  if (mode === "login") {
    return (
      <div className="min-h-screen py-20">
        <div className="max-w-md mx-auto px-4 sm:px-6 lg:px-8">
          <div className="text-center mb-8">
            <button
              onClick={() => {
                limpiarMensajes();
                setMode("landing");
              }}
              className="text-sm text-muted-foreground hover:text-accent transition-colors mb-6"
            >
              ← Atrás
            </button>

            <div className="w-16 h-16 mx-auto mb-6 rounded-2xl bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center">
              <LogIn className="w-8 h-8 text-white" />
            </div>

            <h1 className="text-3xl font-bold mb-2">Iniciar sesión</h1>

            <p className="text-muted-foreground">
              Ingresá con tu email y contraseña.
            </p>
          </div>

          <Card className="p-8" variant="bordered">
            <form className="space-y-6" onSubmit={handleLogin} noValidate>
              <Input
                type="text"
                label="Email"
                placeholder="tu@email.com"
                value={loginForm.email}
                onChange={(e) =>
                  setLoginForm({ ...loginForm, email: e.target.value })
                }
              />

              <Input
                type="password"
                label="Contraseña"
                placeholder="••••••••"
                value={loginForm.contrasena}
                onChange={(e) =>
                  setLoginForm({ ...loginForm, contrasena: e.target.value })
                }
              />

              <Mensajes />

              <Button
                type="submit"
                variant="gradient"
                fullWidth
                size="lg"
                disabled={loading}
              >
                {loading ? "Procesando..." : "Iniciar sesión"}
              </Button>
            </form>

            <div className="mt-6 text-center">
              <p className="text-xs text-muted-foreground mb-3">
                ¿No tenés cuenta?
              </p>

              <button
                onClick={() => {
                  limpiarMensajes();
                  setMode("register-select");
                }}
                className="text-sm text-accent hover:underline font-medium"
              >
                Crear cuenta
              </button>
            </div>
          </Card>
        </div>
      </div>
    );
  }

  if (mode === "register-select") {
    return (
      <div className="min-h-screen py-20">
        <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="text-center mb-12">
            <button
              onClick={() => {
                limpiarMensajes();
                setMode("landing");
              }}
              className="text-sm text-muted-foreground hover:text-accent transition-colors mb-6"
            >
              ← Atrás
            </button>

            <div className="w-16 h-16 mx-auto mb-6 rounded-2xl bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center">
              <UserPlus className="w-8 h-8 text-white" />
            </div>

            <h1 className="text-4xl font-bold mb-4">
              ¿Cómo querés registrarte?
            </h1>

            <p className="text-lg text-muted-foreground">
              Elegí el tipo de cuenta que querés crear.
            </p>
          </div>

          <div className="grid md:grid-cols-2 gap-6">
            <Card
              hover
              className="p-8 cursor-pointer border-2 border-transparent hover:border-accent-purple transition-all"
              onClick={() => {
                limpiarMensajes();
                setMode("register-worker");
              }}
            >
              <div className="w-16 h-16 mx-auto mb-6 rounded-2xl bg-accent-purple/10 flex items-center justify-center">
                <User className="w-8 h-8 text-accent-purple" />
              </div>

              <h2 className="text-2xl font-semibold mb-3 text-center">
                Trabajador
              </h2>

              <p className="text-muted-foreground text-center mb-6">
                Creá tu perfil para postularte a oportunidades laborales.
              </p>

              <Button variant="outline" fullWidth size="lg">
                Registrarme como trabajador
              </Button>
            </Card>

            <Card
              hover
              className="p-8 cursor-pointer border-2 border-transparent hover:border-accent-pink transition-all"
              onClick={() => {
                limpiarMensajes();
                setMode("register-company");
              }}
            >
              <div className="w-16 h-16 mx-auto mb-6 rounded-2xl bg-accent-pink/10 flex items-center justify-center">
                <Building2 className="w-8 h-8 text-accent-pink" />
              </div>

              <h2 className="text-2xl font-semibold mb-3 text-center">
                Empresa
              </h2>

              <p className="text-muted-foreground text-center mb-6">
                Registrá tu empresa para publicar ofertas y gestionar candidatos.
              </p>

              <Button variant="outline" fullWidth size="lg">
                Registrar empresa
              </Button>
            </Card>
          </div>
        </div>
      </div>
    );
  }

  if (mode === "register-worker") {
    return (
      <div className="min-h-screen py-20">
        <div className="max-w-2xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="text-center mb-8">
            <button
              onClick={() => {
                limpiarMensajes();
                setMode("register-select");
              }}
              className="text-sm text-muted-foreground hover:text-accent transition-colors mb-6"
            >
              ← Atrás
            </button>

            <div className="w-16 h-16 mx-auto mb-6 rounded-2xl bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center">
              <User className="w-8 h-8 text-white" />
            </div>

            <h1 className="text-3xl font-bold mb-2">
              Registro de trabajador
            </h1>

            <p className="text-muted-foreground">
              Completá tus datos y enviá el formulario al backend.
            </p>
          </div>

          <Card className="p-8" variant="bordered">
            <form className="space-y-6" onSubmit={handleRegisterWorker} noValidate>
              <div className="grid sm:grid-cols-2 gap-4">
                <Input
                  type="text"
                  label="Email"
                  value={workerForm.email}
                  onChange={(e) =>
                    setWorkerForm({ ...workerForm, email: e.target.value })
                  }
                />

                <Input
                  type="password"
                  label="Contraseña"
                  value={workerForm.contrasena}
                  onChange={(e) =>
                    setWorkerForm({
                      ...workerForm,
                      contrasena: e.target.value,
                    })
                  }
                />
              </div>

              <Input
                label="URL de foto de perfil"
                placeholder="Opcional"
                value={workerForm.fotoPerfilUrl}
                onChange={(e) =>
                  setWorkerForm({
                    ...workerForm,
                    fotoPerfilUrl: e.target.value,
                  })
                }
              />

              <div className="grid sm:grid-cols-2 gap-4">
                <Input
                  label="Nombre"
                  value={workerForm.nombre}
                  onChange={(e) =>
                    setWorkerForm({ ...workerForm, nombre: e.target.value })
                  }
                />

                <Input
                  label="Apellido"
                  value={workerForm.apellido}
                  onChange={(e) =>
                    setWorkerForm({ ...workerForm, apellido: e.target.value })
                  }
                />
              </div>

              <div className="grid sm:grid-cols-2 gap-4">
                <Input
                  label="Cédula"
                  value={workerForm.cedula}
                  onChange={(e) =>
                    setWorkerForm({ ...workerForm, cedula: e.target.value })
                  }
                />

                <Input
                  type="text"
                  label="Edad"
                  value={workerForm.edad}
                  onChange={(e) =>
                    setWorkerForm({ ...workerForm, edad: e.target.value })
                  }
                />
              </div>

              <div className="grid sm:grid-cols-2 gap-4">
                <Input
                  type="text"
                  label="Teléfono"
                  value={workerForm.telefono}
                  onChange={(e) =>
                    setWorkerForm({ ...workerForm, telefono: e.target.value })
                  }
                />

                <Input
                  label="Localidad"
                  value={workerForm.localidad}
                  onChange={(e) =>
                    setWorkerForm({ ...workerForm, localidad: e.target.value })
                  }
                />
              </div>

              <Input
                label="Dirección"
                value={workerForm.direccion}
                onChange={(e) =>
                  setWorkerForm({ ...workerForm, direccion: e.target.value })
                }
              />

              <Select
                label="Disponibilidad horaria"
                value={workerForm.disponibilidadHoraria}
                onChange={(e) =>
                  setWorkerForm({
                    ...workerForm,
                    disponibilidadHoraria: e.target.value,
                  })
                }
              >
                <option value="Inmediata">Inmediata</option>
                <option value="Mañana">Mañana</option>
                <option value="Tarde">Tarde</option>
                <option value="Noche">Noche</option>
                <option value="Tiempo completo">Tiempo completo</option>
                <option value="Medio tiempo">Medio tiempo</option>
                <option value="Fines de semana">Fines de semana</option>
                <option value="Flexible">Flexible</option>
              </Select>

              <Textarea
                label="Experiencia previa"
                value={workerForm.experienciaPrevia}
                onChange={(e) =>
                  setWorkerForm({
                    ...workerForm,
                    experienciaPrevia: e.target.value,
                  })
                }
                rows={4}
              />

              <Textarea
                label="Carta de presentación"
                value={workerForm.cartaPresentacion}
                onChange={(e) =>
                  setWorkerForm({
                    ...workerForm,
                    cartaPresentacion: e.target.value,
                  })
                }
                rows={4}
              />

              <Mensajes />

              <Button
                type="submit"
                variant="gradient"
                fullWidth
                size="lg"
                disabled={loading}
              >
                {loading ? "Procesando..." : "Crear cuenta trabajador"}
              </Button>
            </form>

            <div className="mt-6 text-center">
              <button
                onClick={() => {
                  limpiarMensajes();
                  setMode("login");
                }}
                className="text-sm text-accent hover:underline"
              >
                ¿Ya tenés cuenta? Iniciar sesión
              </button>
            </div>
          </Card>
        </div>
      </div>
    );
  }

  if (mode === "register-company") {
    return (
      <div className="min-h-screen py-20">
        <div className="max-w-2xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="text-center mb-8">
            <button
              onClick={() => {
                limpiarMensajes();
                setMode("register-select");
              }}
              className="text-sm text-muted-foreground hover:text-accent transition-colors mb-6"
            >
              ← Atrás
            </button>

            <div className="w-16 h-16 mx-auto mb-6 rounded-2xl bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center">
              <Building2 className="w-8 h-8 text-white" />
            </div>

            <h1 className="text-3xl font-bold mb-2">Registro de empresa</h1>

            <p className="text-muted-foreground">
              Completá los datos y enviá el formulario al backend.
            </p>
          </div>

          <Card className="p-8" variant="bordered">
            <form className="space-y-6" onSubmit={handleRegisterCompany} noValidate>
              <div className="grid sm:grid-cols-2 gap-4">
                <Input
                  type="text"
                  label="Email"
                  value={companyForm.email}
                  onChange={(e) =>
                    setCompanyForm({ ...companyForm, email: e.target.value })
                  }
                />

                <Input
                  type="password"
                  label="Contraseña"
                  value={companyForm.contrasena}
                  onChange={(e) =>
                    setCompanyForm({
                      ...companyForm,
                      contrasena: e.target.value,
                    })
                  }
                />
              </div>

              <Input
                label="URL de foto o logo"
                placeholder="Opcional"
                value={companyForm.fotoPerfilUrl}
                onChange={(e) =>
                  setCompanyForm({
                    ...companyForm,
                    fotoPerfilUrl: e.target.value,
                  })
                }
              />

              <Input
                label="Nombre de la empresa"
                value={companyForm.nombreEmpresa}
                onChange={(e) =>
                  setCompanyForm({
                    ...companyForm,
                    nombreEmpresa: e.target.value,
                  })
                }
              />

              <Input
                label="Responsable"
                value={companyForm.responsable}
                onChange={(e) =>
                  setCompanyForm({
                    ...companyForm,
                    responsable: e.target.value,
                  })
                }
              />

              <div className="grid sm:grid-cols-2 gap-4">
                <Input
                  type="text"
                  label="Teléfono"
                  value={companyForm.telefono}
                  onChange={(e) =>
                    setCompanyForm({
                      ...companyForm,
                      telefono: e.target.value,
                    })
                  }
                />

                <Input
                  label="RUT"
                  value={companyForm.rut}
                  onChange={(e) =>
                    setCompanyForm({ ...companyForm, rut: e.target.value })
                  }
                />
              </div>

              <div className="grid sm:grid-cols-2 gap-4">
                <Input
                  label="Localidad"
                  value={companyForm.localidad}
                  onChange={(e) =>
                    setCompanyForm({
                      ...companyForm,
                      localidad: e.target.value,
                    })
                  }
                />

                <Input
                  label="Dirección"
                  value={companyForm.direccion}
                  onChange={(e) =>
                    setCompanyForm({
                      ...companyForm,
                      direccion: e.target.value,
                    })
                  }
                />
              </div>

              <Textarea
                label="Descripción de la empresa"
                value={companyForm.descripcionEmpresa}
                onChange={(e) =>
                  setCompanyForm({
                    ...companyForm,
                    descripcionEmpresa: e.target.value,
                  })
                }
                rows={5}
              />

              <Mensajes />

              <Button
                type="submit"
                variant="gradient"
                fullWidth
                size="lg"
                disabled={loading}
              >
                {loading ? "Procesando..." : "Crear cuenta empresa"}
              </Button>
            </form>

            <div className="mt-6 text-center">
              <button
                onClick={() => {
                  limpiarMensajes();
                  setMode("login");
                }}
                className="text-sm text-accent hover:underline"
              >
                ¿Ya tenés cuenta? Iniciar sesión
              </button>
            </div>
          </Card>
        </div>
      </div>
    );
  }

  return null;
}