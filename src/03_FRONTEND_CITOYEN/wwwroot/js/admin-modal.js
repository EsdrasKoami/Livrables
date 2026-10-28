export function ouvrirModal(dialog) {
    if (dialog && !dialog.open) {
        dialog.showModal();
    }
}

export function fermerModal(dialog) {
    if (dialog && dialog.open) {
        dialog.close();
    }
}