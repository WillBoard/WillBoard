const filePreviewConfigurationKey = 'file-preview';

let filePreviewConfiguration = {
  gifAnimationAvailability: false,
  hiddenPostCollection: {}
};

if (localStorage.getItem(filePreviewConfigurationKey) == null) {
  localStorage.setItem(filePreviewConfigurationKey, JSON.stringify(filePreviewConfiguration));
}
else {
  filePreviewConfiguration = JSON.parse(localStorage.getItem(filePreviewConfigurationKey));
}

function updateGifAnimationAvailability(event) {
  filePreviewConfiguration.gifAnimationAvailability = event.target.checked;
  localStorage.setItem(filePreviewConfigurationKey, JSON.stringify(filePreviewConfiguration));
}

document.addEventListener('DOMContentLoaded', function (event) {
  document.querySelector('aside .settings').appendChild(createCheckboxSettingElement('Animated GIFs (source)', filePreviewConfiguration.gifAnimationAvailability, 'change', updateGifAnimationAvailability));

  let filePreviewDivElementCollection = document.querySelectorAll('.file[data-mime]');
  for (let filePreviewDivElement of filePreviewDivElementCollection) {
    addAndEnableHideFilePreviewOption(filePreviewDivElement);

    if (filePreviewConfiguration.gifAnimationAvailability === true) {
      let mimeAttribute = filePreviewDivElement.getAttribute('data-mime');
      let spoilerAttribute = filePreviewDivElement.getAttribute('data-spoiler');
      if (mimeAttribute === 'image/gif' && spoilerAttribute === 'false') {
        enableFilePreviewGifAnimation(filePreviewDivElement);
      }
    }
  }

  window.addEventListener('after-create-post-section-element-event', function (event) {
    let postSectionElement = event.detail.element;
    let filePreviewDivElement = postSectionElement.querySelector('.file[data-mime]');

    if (filePreviewDivElement == null) {
      return;
    }

    addAndEnableHideFilePreviewOption(filePreviewDivElement);

    if (filePreviewConfiguration.gifAnimationAvailability === true) {
      let mimeAttribute = filePreviewDivElement.getAttribute('data-mime');
      let spoilerAttribute = filePreviewDivElement.getAttribute('data-spoiler');
      if (mimeAttribute === 'image/gif' && spoilerAttribute === 'false') {
        enableFilePreviewGifAnimation(filePreviewDivElement);
      }
    }
  }, false);
});

function addAndEnableHideFilePreviewOption(filePreviewDivElement) {
  let postSectionElement = filePreviewDivElement.closest('section.thread, section.reply');
  let optionsAsideElement = postSectionElement.querySelector('aside.options');
  let boardId = postSectionElement.getAttribute('data-boardid');
  let postId = postSectionElement.getAttribute('data-postid');

  if (filePreviewDivElement.querySelector('img, video') != null) {
    let hidden = false;
    if (filePreviewConfiguration.hiddenPostCollection[boardId] != null) {
      if (filePreviewConfiguration.hiddenPostCollection[boardId][postId] != null) {
        filePreviewDivElement.classList.add('hide');
        filePreviewConfiguration.hiddenPostCollection[boardId][postId] = Date.now();
        localStorage.setItem(filePreviewConfigurationKey, JSON.stringify(filePreviewConfiguration));
        hidden = true;
      }
    }

    if (viewConfiguration.boardViewType !== boardViewType.classicBoard && viewConfiguration.boardViewType !== boardViewType.classicThread) {
      return;
    }

    let hideFilePreviewOptionAnchorElement = document.createElement('a');
    hideFilePreviewOptionAnchorElement.innerText = hidden === true ? localization.unhidePreview : localization.hidePreview;
    hideFilePreviewOptionAnchorElement.classList.add('file-preview');
    hideFilePreviewOptionAnchorElement.addEventListener('click', toggleHideFilePreview);
    optionsAsideElement.appendChild(hideFilePreviewOptionAnchorElement);
  }
}

function toggleHideFilePreview(event) {
  let hideFilePreviewOptionAnchorElement = event.currentTarget;
  let postSectionElement = hideFilePreviewOptionAnchorElement.closest('section.thread, section.reply');
  let boardId = postSectionElement.getAttribute('data-boardid');
  let postId = postSectionElement.getAttribute('data-postid');

  let fileDivElement = postSectionElement.querySelector('.file[data-mime]');

  if (fileDivElement.classList.contains('hide') === true) {
    fileDivElement.classList.remove('hide');

    filePreviewConfiguration.hiddenPostCollection[boardId][postId] = undefined;
    localStorage.setItem(filePreviewConfigurationKey, JSON.stringify(filePreviewConfiguration));

    hideFilePreviewOptionAnchorElement.innerText = localization.hidePreview;
  }
  else {
    fileDivElement.classList.add('hide');

    if (filePreviewConfiguration.hiddenPostCollection[boardId] == null) {
      filePreviewConfiguration.hiddenPostCollection[boardId] = {};
    }

    filePreviewConfiguration.hiddenPostCollection[boardId][postId] = Date.now();
    localStorage.setItem(filePreviewConfigurationKey, JSON.stringify(filePreviewConfiguration));

    hideFilePreviewOptionAnchorElement.innerText = localization.unhidePreview;
  }
}

function enableFilePreviewGifAnimation(filePreviewDivElement) {
  filePreviewDivElement.firstElementChild.firstElementChild.src = filePreviewDivElement.firstElementChild.getAttribute('href');
}
