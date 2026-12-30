document.addEventListener('DOMContentLoaded', function (event) {
  let panelLabelElementCollection = document.querySelectorAll('body > nav > aside > label');
  for (let panelLabelElement of panelLabelElementCollection) {
    panelLabelElement.addEventListener('click', closeOtherPanels);
  }
});

function closeOtherPanels(event) {
  let panelLabelElement = event.currentTarget;
  let forAttribute = panelLabelElement.getAttribute('for');
  let otherCheckedInputElementCollection = document.querySelectorAll(`body > nav > aside > input[type=checkbox]:checked:not([id='${forAttribute}'])`);
  for (let otherCheckedInputElement of otherCheckedInputElementCollection) {
    otherCheckedInputElement.checked = false;
  }
}
