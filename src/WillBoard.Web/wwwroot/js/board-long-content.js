document.addEventListener('DOMContentLoaded', function (event) {
  if (viewConfiguration.boardViewType === boardViewType.classicBoard || viewConfiguration.boardViewType === boardViewType.classicThread) {
    let postSectionElementCollection = document.querySelectorAll('section.thread, section.reply');
    for (let postSectionElement of postSectionElementCollection) {
      addLongContent(postSectionElement);
    }
  }

  window.addEventListener('after-create-post-section-element-event', function (event) {
    let postSectionElement = event.detail.element;

    // Temporary adding and removing postSectionElement in DOM for calculation of height
    postSectionElement.style.visibility = 'hidden';
    let temporaryPostSectionElement = document.body.querySelector('main').appendChild(postSectionElement);

    addLongContent(temporaryPostSectionElement);

    temporaryPostSectionElement.remove();
    temporaryPostSectionElement.style.visibility = null;
  }, false);
});

function addLongContent(postSectionElement) {
  let contentDivElement = postSectionElement.querySelector('div.content');
  let contentDivElementBoundingClientRect = contentDivElement.getBoundingClientRect();
  let contentHeight = contentDivElementBoundingClientRect.height;

  if (contentHeight > 448) {
    if (postSectionElement.hasAttribute('data-long-content-expanded') === true) {
      return;
    }

    postSectionElement.setAttribute('data-long-content-expanded', false);

    let longContentOmittedDivElement = document.createElement('div');
    longContentOmittedDivElement.classList.add('long-content-omitted');

    let textSpanElement = document.createElement('span');
    textSpanElement.innerText = `${localization.longContentOmitted}.`;
    longContentOmittedDivElement.appendChild(textSpanElement);

    let showAnchorElement = document.createElement('a');
    showAnchorElement.innerText = localization.show;
    showAnchorElement.addEventListener('click', toggleLongContent);
    longContentOmittedDivElement.appendChild(showAnchorElement);

    contentDivElement.after(longContentOmittedDivElement);
  }
}

function toggleLongContent(event) {
  let postSectionElement = event.target.closest('section.thread, section.reply');
  let longContentExpandedAttribute = postSectionElement.getAttribute('data-long-content-expanded');
  let textSpanElement = postSectionElement.querySelector('div.long-content-omitted span');
  let showAnchorElement = postSectionElement.querySelector('div.long-content-omitted a');

  if (longContentExpandedAttribute === 'false') {
    postSectionElement.setAttribute('data-long-content-expanded', true);
    textSpanElement.textContent = `${localization.longContentExpanded}.`;
    showAnchorElement.textContent = localization.hide;
  }
  else if (longContentExpandedAttribute === 'true') {
    postSectionElement.setAttribute('data-long-content-expanded', false);
    textSpanElement.textContent = `${localization.longContentOmitted}.`;
    showAnchorElement.textContent = localization.show;
  }
}
