import { useAuth } from '../../hooks/useAuth';
import { Button } from '../../components/ui/Button';
import { Card } from '../../components/ui/Card';
import { AlertTriangle, Clock } from 'lucide-react';

export function PendingApprovalPage() {
  const { user, logout } = useAuth();

  return (
    <div className="min-h-screen py-20">
      <div className="max-w-3xl mx-auto px-4 sm:px-6 lg:px-8">
        <Card className="p-8" variant="bordered">
          <div className="text-center mb-8">
            <div className="mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-2xl bg-accent-pink/10">
              <AlertTriangle className="w-8 h-8 text-accent-pink" />
            </div>
            <h1 className="text-3xl font-bold mb-2">Cuenta en revisión</h1>
            <p className="text-muted-foreground max-w-xl mx-auto">
              Gracias por registrarte. Un administrador revisará tu información manualmente antes de activar tu cuenta.
            </p>
          </div>

          <div className="space-y-4">
            <div className="rounded-2xl border border-border bg-muted p-4">
              <p className="text-sm text-muted-foreground mb-2">Estado actual</p>
              <p className="font-medium">{user?.approved ? 'Aprobada' : 'Pendiente de aprobación'}</p>
              <p className="text-sm text-muted-foreground">Tu cuenta será habilitada una vez que un administrador revise tus datos.</p>
            </div>

            <Button variant="gradient" size="lg" disabled>
              Esperando aprobación
            </Button>
            <Button onClick={logout} variant="outline" size="lg">
              Cerrar sesión
            </Button>
          </div>

          <div className="mt-8 text-sm text-muted-foreground">
            <p className="mb-2">Consejo:</p>
            <p>Revisa tu email para confirmar que has recibido mensajes de FirstWork y evita perder notificaciones importantes.</p>
            <p>Si no recibes respuesta en 24 horas, envía un correo a soporte.</p>
          </div>
        </Card>
      </div>
    </div>
  );
}

