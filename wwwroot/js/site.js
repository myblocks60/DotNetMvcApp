document.addEventListener('DOMContentLoaded', () => {
  const sidebar = document.getElementById('mbSidebar');
  const toggleBtn = document.getElementById('mbSidebarToggle');
  if (toggleBtn && sidebar) {
    toggleBtn.addEventListener('click', () => sidebar.classList.toggle('open'));
  }

  // Ctrl+K focuses quick guest search
  const searchInput = document.getElementById('mbGlobalSearch');
  document.addEventListener('keydown', (e) => {
    if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
      e.preventDefault();
      searchInput?.focus();
    }
  });

  // Auto-hide toast after 4 seconds
  const toastEl = document.getElementById('mbToast');
  if (toastEl) {
    setTimeout(() => {
      toastEl.style.opacity = '0';
      toastEl.style.transition = 'opacity 0.4s ease';
      setTimeout(() => toastEl.remove(), 450);
    }, 4000);
  }
});
