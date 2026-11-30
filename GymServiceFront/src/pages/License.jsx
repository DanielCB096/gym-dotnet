import { useCallback, useEffect, useState } from 'react';
import { KeyRound, RefreshCw } from 'lucide-react';
import api from '../services/api';
import PageHeader from '../components/ui/PageHeader';
import Card from '../components/ui/Card';
import Button from '../components/ui/Button';

export default function License() {
  const [info, setInfo] = useState(null);
  const [content, setContent] = useState('');
  const [loading, setLoading] = useState(true);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');

  const load = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const response = await api.get('/license');
      setInfo(response.data);
    } catch (err) {
      setError(err.response?.data?.message || 'No se pudo consultar la licencia.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    load();
  }, [load]);

  const importar = async (event) => {
    event.preventDefault();
    setError('');
    setNotice('');
    if (!content.trim()) {
      setError('Pega el contenido de la licencia.');
      return;
    }

    setBusy(true);
    try {
      const response = await api.post('/license', { content: content.trim() });
      setInfo(response.data);
      setContent('');
      setNotice(response.data.message || 'Licencia importada.');
    } catch (err) {
      setError(err.response?.data?.message || 'No se pudo importar la licencia.');
    } finally {
      setBusy(false);
    }
  };

  const status = info?.status;
  const warning = status?.showWarning;

  return (
    <div className="space-y-6">
      <PageHeader
        title="Licencia"
        subtitle="Licencia offline de Centro Fit; solo avisa, nunca bloquea la operación"
        actions={
          <Button variant="ghost" icon={RefreshCw} onClick={load} loading={loading}>
            Actualizar
          </Button>
        }
      />

      {error && (
        <div className="rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
          {error}
        </div>
      )}
      {notice && (
        <div className="rounded-lg border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm text-emerald-700">
          {notice}
        </div>
      )}

      <Card title="Estado" subtitle="La licencia se guarda junto a la instalación">
        {loading && <p className="text-sm text-slate-500">Consultando…</p>}
        {!loading && status && (
          <div className="space-y-3">
            <div className="flex flex-wrap items-center gap-2">
              <span
                className={`inline-flex items-center rounded-full px-3 py-1 text-xs font-semibold ${
                  warning ? 'bg-amber-100 text-amber-800' : 'bg-emerald-100 text-emerald-800'
                }`}
              >
                {status.title}
              </span>
              {status.hasLicense && (
                <span className="text-sm text-slate-500">
                  {status.customer} · {status.licenseId}
                </span>
              )}
            </div>
            <p className="text-sm text-slate-600">{status.detail}</p>
            {status.trialDaysRemaining > 0 && (
              <p className="text-sm text-slate-500">
                Días de prueba restantes: <strong>{status.trialDaysRemaining}</strong>
              </p>
            )}
            {status.supportUntil && (
              <p className="text-sm text-slate-500">Soporte hasta: {status.supportUntil}</p>
            )}
            <p className="text-xs text-slate-400">
              Archivo: <code>{info.licensePath}</code>
              {info.licenseFileExists ? '' : ' (sin licencia)'}
            </p>
            {!info.publicKeyConfigured && (
              <p className="rounded-lg bg-amber-50 px-3 py-2 text-sm text-amber-800">
                No se encontró la llave pública de Centro Fit.
              </p>
            )}
          </div>
        )}
      </Card>

      <Card
        title="Importar licencia"
        subtitle="Pega el contenido del archivo .sml entregado por el proveedor"
      >
        <form onSubmit={importar} className="space-y-4">
          <textarea
            rows="6"
            value={content}
            onChange={(event) => setContent(event.target.value)}
            placeholder="Contenido de la licencia"
            className="w-full rounded-lg border border-slate-300 p-3 font-mono text-xs focus:border-brand-500 focus:outline-none"
          />
          <div className="flex items-center gap-3">
            <Button type="submit" icon={KeyRound} loading={busy}>
              Importar licencia
            </Button>
            <span className="text-xs text-slate-400">
              Solo dueño o administrador con permiso de configuración.
            </span>
          </div>
        </form>
      </Card>
    </div>
  );
}
