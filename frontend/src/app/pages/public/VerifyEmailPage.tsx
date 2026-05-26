import { useState } from 'react';
import { Mail, CheckCircle2, ArrowRight } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { Button } from '../../components/ui/Button';
import { Card } from '../../components/ui/Card';
import { useAuth } from '../../hooks/useAuth';

export function VerifyEmailPage() {
  const navigate = useNavigate();
  const { user, verifyEmail, resendVerification, logout } = useAuth();
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState('');
  const [error, setError] = useState('');

  if (!user) {
    navigate('/auth');
    return null;
  }

  const handleVerify = async () => {
    setLoading(true);
    setError('');
    setMessage('');

    try {
      await verifyEmail();
      setMessage('Email verified successfully. You can now access all approved features.');
      navigate(user.role === 'worker' ? '/worker/dashboard' : '/company/dashboard');
    } catch (err) {
      setError('Unable to verify your email. Please try again later.');
    } finally {
      setLoading(false);
    }
  };

  const handleResend = async () => {
    setLoading(true);
    setError('');
    setMessage('');

    try {
      await resendVerification();
      setMessage('Verification email resent. Revisa tu bandeja de entrada.');
    } catch (err) {
      setError('No se pudo enviar el correo de verificación. Intenta más tarde.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen py-20">
      <div className="max-w-3xl mx-auto px-4 sm:px-6 lg:px-8">
        <Card className="p-8" variant="bordered">
          <div className="text-center mb-8">
            <div className="mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-2xl bg-accent-purple/10">
              <Mail className="w-8 h-8 text-accent-purple" />
            </div>
            <h1 className="text-3xl font-bold mb-2">Verifica tu correo</h1>
            <p className="text-muted-foreground max-w-xl mx-auto">
              Te enviamos un enlace de verificación para garantizar que tu cuenta es real.
              Esto ayuda a reducir bots, spam y mejorar la confianza en la plataforma.
            </p>
          </div>

          <div className="space-y-4">
            <p className="text-sm text-muted-foreground">
              Tu correo actual es: <span className="font-medium text-foreground">{user.email}</span>
            </p>
            <Button onClick={handleVerify} variant="gradient" size="lg" disabled={loading}>
              <CheckCircle2 className="w-4 h-4" />
              Confirmar verificación
            </Button>
            <Button onClick={handleResend} variant="outline" size="lg" disabled={loading}>
              Reenviar correo de verificación
            </Button>
            <Button onClick={logout} variant="ghost" size="lg">
              Cerrar sesión
            </Button>
          </div>

          {message && <p className="mt-6 text-sm text-foreground">{message}</p>}
          {error && <p className="mt-6 text-sm text-destructive">{error}</p>}
        </Card>
      </div>
    </div>
  );
}


