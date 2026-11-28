import React, { useEffect, useState } from 'react';
import apiClient, { getApiKey, setApiKey, getErrorMessage, hasApiAccess } from '../api/client';
import { useTranslation } from '../i18n/translations';
import Modal from './ui/Modal';

const ApiKeyGate: React.FC = () => {
  const { t } = useTranslation();
  const [show, setShow] = useState(false);
  const [manualKey, setManualKey] = useState('');
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let active = true;
    const onKeyChange = () => {
      if (getApiKey()) setShow(false);
    };
    window.addEventListener('RetroArr_apiKey_changed', onKeyChange);

    hasApiAccess().then(allowed => {
      if (active) setShow(!allowed);
    });

    return () => {
      active = false;
      window.removeEventListener('RetroArr_apiKey_changed', onKeyChange);
    };
  }, []);

  const save = async () => {
    const trimmed = manualKey.trim();
    if (!trimmed) return;
    setBusy(true);
    setError(null);
    try {
      // Verify the key works before persisting it, otherwise the gate
      // happily closes and the user thinks they're set when every
      // subsequent request will 401.
      await apiClient.get('/system/status', { headers: { 'X-Api-Key': trimmed }, timeout: 8000 });
      setApiKey(trimmed); // fires RetroArr_apiKey_changed -> hub reconnect + this modal closes
      setManualKey('');
    } catch (e) {
      setError(getErrorMessage(e, t('apiKeyVerifyFailed')));
    } finally {
      setBusy(false);
    }
  };

  if (!show) return null;

  return (
    <Modal
      isOpen={show}
      onClose={() => { /* gate is intentionally undismissable until a valid key is set */ }}
      title={t('apiKeyNoneTitle')}
      maxWidth="540px"
    >
      <div style={{ display: 'grid', gap: 12 }}>
        <p style={{ margin: 0, lineHeight: 1.55 }}>
          {t('apiKeyNoneBody')}
        </p>

        <code style={{ display: 'block', padding: '8px 12px', background: 'var(--ctp-surface0, #313244)', borderRadius: 4, fontSize: 12, overflowX: 'auto' }}>
          docker exec -it retroarr cat /app/config/apikey.json
        </code>

        <small style={{ color: 'var(--ctp-overlay0, #6c7086)', lineHeight: 1.5 }}>
          {t('apiKeyNoneHint')}
        </small>

        <div style={{ display: 'flex', gap: 8, marginTop: 8 }}>
          <input
            type="text"
            value={manualKey}
            onChange={(e) => setManualKey(e.target.value)}
            placeholder={t('apiKeyPaste')}
            style={{ flex: 1, padding: '8px 10px', background: 'var(--ctp-base, #1e1e2e)', color: 'var(--ctp-text, #cdd6f4)', border: '1px solid var(--ctp-overlay0, #6c7086)', borderRadius: 4 }}
            disabled={busy}
            onKeyDown={(e) => { if (e.key === 'Enter') save(); }}
            autoFocus
          />
          <button
            type="button"
            className="btn-primary"
            onClick={save}
            disabled={busy || !manualKey.trim()}
          >
            {busy ? t('apiKeyVerifying') : t('save')}
          </button>
        </div>

        {error && <div className="alert alert-error" style={{ margin: 0 }}>{error}</div>}

        <small style={{ color: 'var(--ctp-overlay0, #6c7086)' }}>
          {t('apiKeyPasteHint')}
        </small>
      </div>
    </Modal>
  );
};

export default ApiKeyGate;
