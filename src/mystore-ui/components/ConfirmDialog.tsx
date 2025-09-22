import React from 'react';
import { Modal } from './Modal';
import { Button } from './Button';

interface ConfirmDialogProps {
  open: boolean;
  title?: string;
  message: string;
  confirming?: boolean;
  onCancel: () => void;
  onConfirm: () => void;
  confirmLabel?: string;
  cancelLabel?: string;
}

export const ConfirmDialog: React.FC<ConfirmDialogProps> = ({
  open,
  title = 'Confirm',
  message,
  confirming = false,
  onCancel,
  onConfirm,
  confirmLabel = 'Delete',
  cancelLabel = 'Cancel'
}) => (
  <Modal open={open} onClose={onCancel} title={title}>
    <p className="text-sm text-slate-600 dark:text-slate-300">{message}</p>
    <div className="flex justify-end gap-2 pt-2">
      <Button variant="ghost" onClick={onCancel} disabled={confirming}>{cancelLabel}</Button>
      <Button variant="danger" onClick={onConfirm} loading={confirming}>{confirmLabel}</Button>
    </div>
  </Modal>
);
