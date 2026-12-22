const curbConfigurationKey = 'curb';

let curbConfiguration = {
  postCollection: {}
};

if (localStorage.getItem(curbConfigurationKey) == null) {
  localStorage.setItem(curbConfigurationKey, JSON.stringify(curbConfiguration));
}
else {
  curbConfiguration = JSON.parse(localStorage.getItem(curbConfigurationKey));
}

document.addEventListener('DOMContentLoaded', function (event) {
  if (viewConfiguration.boardViewType !== boardViewType.classicBoard && viewConfiguration.boardViewType !== boardViewType.classicThread) {
    return;
  }

  checkCurbCollection();

  let optionElementCollection = document.querySelectorAll('article.thread aside.options');
  for (let optionElement of optionElementCollection) {
    addCurbOption(optionElement);
  }

  let replySectionElementCollection = document.querySelectorAll('section.reply');
  for (let replySectionElement of replySectionElementCollection) {
    enableReplyCurb(replySectionElement);
  }

  let threadArticleElementCollection = document.querySelectorAll('article.thread');
  for (let threadArticleElement of threadArticleElementCollection) {
    enableThreadCurb(threadArticleElement);
  }

  window.addEventListener('after-create-post-section-element-event', function (event) {
    let postSectionElement = event.detail.element;

    if (postSectionElement.classList.contains('thread') === true) {
      return;
    }

    let optionsAsideElement = postSectionElement.querySelector('aside.options');
    addCurbOption(optionsAsideElement);
    enableReplyCurb(postSectionElement);
  }, false);

  window.addEventListener('after-create-thread-article-element-event', function (event) {
    let postArticleElement = event.detail.element;
    let threadSectionElement = postArticleElement.querySelector('section.thread');
    let optionsAsideElement = threadSectionElement.querySelector('aside.options');
    addCurbOption(optionsAsideElement);
    enableThreadCurb(postArticleElement);
  }, false);
});

function checkCurbCollection() {
  for (let boardId in curbConfiguration.postCollection) {
    for (let postId in curbConfiguration.postCollection[boardId]) {
      if (curbConfiguration.postCollection[boardId][postId] < Date.now() - 1000 * 60 * 60 * 24 * 180) {
        curbConfiguration.postCollection[boardId][postId] = undefined;
        localStorage.setItem(curbConfigurationKey, JSON.stringify(curbConfiguration));
      }
    }
  }
}

function addCurbOption(optionElement) {
  let curbOptionAnchorElement = document.createElement('a');
  curbOptionAnchorElement.classList.add('curb');
  curbOptionAnchorElement.textContent = localization.curb;
  curbOptionAnchorElement.addEventListener('click', toggleCurb);
  optionElement.appendChild(curbOptionAnchorElement);
}

function enableReplyCurb(replySectionElement) {
  let boardId = replySectionElement.getAttribute('data-boardid');
  let postId = replySectionElement.getAttribute('data-postid');

  if (curbConfiguration.postCollection[boardId] == null) {
    return;
  }

  if (curbConfiguration.postCollection[boardId][postId] == null) {
    return;
  }

  replySectionElement.classList.add('curb');

  let curbOptionAnchorElement = replySectionElement.querySelector('.options a.curb');
  curbOptionAnchorElement.textContent = localization.uncurb;

  curbConfiguration.postCollection[boardId][postId] = Date.now();
  localStorage.setItem(curbConfigurationKey, JSON.stringify(curbConfiguration));
}

function enableThreadCurb(threadArticleElement) {
  let boardId = threadArticleElement.getAttribute('data-boardid');
  let postId = threadArticleElement.getAttribute('data-threadid');

  if (curbConfiguration.postCollection[boardId] == null) {
    return;
  }

  if (curbConfiguration.postCollection[boardId][postId] == null) {
    return;
  }

  threadArticleElement.classList.add('curb');

  let curbOptionAnchorElement = threadArticleElement.querySelector('section.thread .options a.curb');
  curbOptionAnchorElement.textContent = localization.uncurb;

  curbConfiguration.postCollection[boardId][postId] = Date.now();
  localStorage.setItem(curbConfigurationKey, JSON.stringify(curbConfiguration));
}

function toggleCurb(event) {
  let threadArticleElement = event.target.closest('article.thread');
  let postSectionElement = event.target.closest('section.thread, section.reply');
  let boardId = postSectionElement.getAttribute('data-boardid');
  let postId = postSectionElement.getAttribute('data-postid');

  if (event.target.textContent === localization.curb) {
    if (postSectionElement.classList.contains('thread') === true) {
      threadArticleElement.classList.add('curb');
    }
    else if (postSectionElement.classList.contains('reply') === true) {
      postSectionElement.classList.add('curb');
    }

    event.target.textContent = localization.uncurb;

    if (curbConfiguration.postCollection[boardId] == null) {
      curbConfiguration.postCollection[boardId] = {};
    }

    curbConfiguration.postCollection[boardId][postId] = Date.now();
    localStorage.setItem(curbConfigurationKey, JSON.stringify(curbConfiguration));
  }
  else if (event.target.textContent === localization.uncurb) {
    if (postSectionElement.classList.contains('thread') === true) {
      threadArticleElement.classList.remove('curb');
    }
    else if (postSectionElement.classList.contains('reply') === true) {
      postSectionElement.classList.remove('curb');
    }

    event.target.textContent = localization.curb;

    curbConfiguration.postCollection[boardId][postId] = undefined;
    localStorage.setItem(curbConfigurationKey, JSON.stringify(curbConfiguration));
  }
}
