'use strict';

const tooltips = document.querySelectorAll('.tooltip');

tooltips.forEach((tooltip) => {
  tooltip.addEventListener('mouseover', onTooltipHover);
  tooltip.addEventListener('mouseleave', onTooltipHover);
});

function onTooltipHover(evt) {
  evt.currentTarget.classList.toggle('tooltip-animated', evt.type === 'mouseover');
}
