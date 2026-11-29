(() => {
  document.querySelectorAll('details[data-check-picker]').forEach(picker => {
    const summary = picker.querySelector('[data-picker-toggle]');
    const menu = picker.querySelector('[data-picker-menu]');
    const label = picker.querySelector('[data-picker-label]');
    const search = picker.querySelector('[data-picker-search]');
    const options = [...picker.querySelectorAll('[data-option]')];
    const boxes = options.map(option => option.querySelector('input[type="checkbox"]'));

    const updateLabel = () => {
      const selected = options
        .filter(option => option.querySelector('input').checked)
        .map(option => option.textContent.trim());
      label.textContent = selected.length === 0
        ? 'Selecciona servicios'
        : selected.length <= 2
          ? selected.join(', ')
          : `${selected.length} servicios seleccionados`;
    };

    picker.addEventListener('toggle', () => {
      menu.hidden = !picker.open;
      summary.setAttribute('aria-expanded', String(picker.open));
      if (picker.open) search.focus();
    });
    boxes.forEach(box => box.addEventListener('change', updateLabel));
    search.addEventListener('input', () => {
      const term = search.value.trim().toLocaleLowerCase();
      options.forEach(option => {
        option.hidden = !option.textContent.toLocaleLowerCase().includes(term);
      });
    });
    document.addEventListener('click', event => {
      if (!picker.contains(event.target)) picker.open = false;
    });
    document.addEventListener('keydown', event => {
      if (event.key === 'Escape') picker.open = false;
    });
    updateLabel();
  });
})();
