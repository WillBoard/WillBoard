const boardViewType = {
  none: 0,
  classicBoard: 1,
  classicThread: 2,
  catalog: 3,
  search: 4
};

const verificationType = {
  none: 0,
  classicCaptcha: 1,
  reCaptcha: 2,
  turnstile: 3
};

function customReviver(key, value, context) {
  if (key === 'ipNumber') {
    return BigInt(context.source);
  }
  return value;
}

function getBoardClassicPath(boardId) {
  return `/${boardId}`;
}

function getBoardClassicThreadPath(boardId, threadId, last = 0) {
  if (last > 0) {
    return `/${boardId}/thread/${threadId}/${last}`;
  }

  return `/${boardId}/thread/${threadId}`;
}

function getApiCaptchaPath(boardId) {
  return `/api/${boardId}/captcha`;
}

function getApiVerificationPath(boardId, thread) {
  return `/api/${boardId}/verification/${thread}`;
}

function getApiPostPath(boardId) {
  return `/api/${boardId}/post`;
}

function getApiPostsPath(boardId, postId) {
  return `/api/${boardId}/posts/${postId}`;
}

function getApiRepliesPath(boardId, threadId, last = 0) {
  if (last > 0) {
    return `/api/${boardId}/replies/${threadId}/${last}`;
  }

  return `/api/${boardId}/replies/${threadId}`;
}

function getApiSynchronizationPath(boardId) {
  return `/api/${boardId}/synchronization`;
}

async function getVerificationAsync(boardId, thread) {
  try {
    let path = getApiVerificationPath(boardId, thread);

    let fetchResponse = await fetch(path, {
      cache: 'no-cache',
      headers: {
        'accept': 'application/json'
      },
      credentials: 'same-origin',
      method: 'GET'
    });

    let responseJson = await fetchResponse.text();
    let response = JSON.parse(responseJson, customReviver);

    if (response.error != null) {
      console.error(`Error with status ${response.error.status}.`, response.error);
      return null;
    }

    return response.data;
  }
  catch (error) {
    console.error('Unknown error.', error);
    return null;
  }
}

async function getPostAsync(boardId, postId) {
  try {
    let path = getApiPostsPath(boardId, postId);

    let fetchResponse = await fetch(path, {
      cache: 'no-cache',
      headers: {
        'accept': 'application/json'
      },
      credentials: 'same-origin',
      method: 'GET'
    });

    let responseJson = await fetchResponse.text();
    let response = JSON.parse(responseJson, customReviver);

    if (response.error != null) {
      console.error(`Error with status ${response.error.status}.`, response.error);
      return null;
    }

    return response.data;
  }
  catch (error) {
    console.error('Unknown error.', error);
    return null;
  }
}

async function getRepliesAsync(boardId, threadId, last = 0) {
  try {
    let path = getApiRepliesPath(boardId, threadId, last);

    let fetchResponse = await fetch(path, {
      cache: 'no-cache',
      headers: {
        'accept': 'application/json'
      },
      credentials: 'same-origin',
      method: 'GET'
    });

    let responseJson = await fetchResponse.text();
    let response = JSON.parse(responseJson, customReviver);

    if (response.error != null) {
      console.error(`Error with status ${response.error.status}.`, response.error);
      return null;
    }

    return response.data;
  }
  catch (error) {
    console.error('Unknown error.', error);
    return null;
  }
}

function isNullOrEmpty(value) {
  if (value == null) {
    return true;
  }

  if (value === '') {
    return true;
  }

  return false;
}

function parseUtcIso8601StringToRfc3339String(date) {
  let substring = date.substring(0, 19);
  let utcDate = `${substring}Z`;
  return new Date(utcDate).toISOString().replace('T', ' ').substring(0, 19);
}

function createOmittedRepliesDivElement(threadArticleElement, replyCount, replyPreviewMaximum) {
  let boardId = threadArticleElement.getAttribute('data-boardid');
  let threadId = threadArticleElement.getAttribute('data-threadid');

  let omittedRepliesDivElement = document.createElement('div');
  omittedRepliesDivElement.classList.add('replies-omitted');

  let countSpanElement = document.createElement('span');
  countSpanElement.innerText = replyCount - replyPreviewMaximum;
  omittedRepliesDivElement.appendChild(countSpanElement);

  let textSpanElement = document.createElement('span');
  textSpanElement.innerText = (replyCount - replyPreviewMaximum) > 1 ? `${localization.repliesOmitted}.` : `${localization.replyOmitted}.`;
  omittedRepliesDivElement.appendChild(textSpanElement);

  let showAnchorElement = document.createElement('a');
  let threadPath = getBoardClassicThreadPath(boardId, threadId);

  showAnchorElement.setAttribute('href', threadPath);
  showAnchorElement.innerText = localization.show;
  showAnchorElement.addEventListener('click', toggleExpandRepliesAsync);
  omittedRepliesDivElement.appendChild(showAnchorElement);

  return omittedRepliesDivElement;
}

function addOrUpdateOmittedRepliesDivElement(threadArticleElement) {
  let pinnedAttribute = threadArticleElement.getAttribute('data-pinned');
  let replyCount = parseInt(threadArticleElement.getAttribute('data-reply-count'));
  let replyPreviewMaximum = pinnedAttribute === 'true' ? boardConfiguration.threadPinReplyPreviewMaximum : boardConfiguration.threadReplyPreviewMaximum;

  let omittedRepliesDivElement = threadArticleElement.querySelector('section.thread div.replies-omitted');

  if (omittedRepliesDivElement == null) {
    if (replyCount > replyPreviewMaximum) {
      let createdOmittedRepliesDivElement = createOmittedRepliesDivElement(threadArticleElement, replyCount, replyPreviewMaximum);
      threadArticleElement.querySelector('section.thread').appendChild(createdOmittedRepliesDivElement);
    }
  }
  else {
    if (replyCount <= replyPreviewMaximum) {
      omittedRepliesDivElement.remove();
      threadArticleElement.setAttribute('data-replies-expanded', 'false');
    }
    else {
      threadArticleElement.querySelector('section.thread .replies-omitted span:nth-of-type(1)').textContent = replyCount - replyPreviewMaximum;

      if (threadArticleElement.getAttribute('data-replies-expanded') === 'true') {
        threadArticleElement.querySelector('section.thread .replies-omitted span:nth-of-type(2)').textContent = (replyCount - replyPreviewMaximum) > 1 ? `${localization.repliesExpanded}.` : `${localization.replyExpanded}.`;
      }
      else {
        threadArticleElement.querySelector('section.thread .replies-omitted span:nth-of-type(2)').textContent = (replyCount - replyPreviewMaximum) > 1 ? `${localization.repliesOmitted}.` : `${localization.replyOmitted}.`;
      }
    }
  }
}

function addOrUpdateLastRepliesAnchorElement(threadArticleElement) {
  let boardIdAttribute = threadArticleElement.getAttribute('data-boardid');
  let threadIdAttribute = threadArticleElement.getAttribute('data-threadid');
  let replyCount = parseInt(threadArticleElement.getAttribute('data-reply-count'));

  let lastRepliesAnchorElement = threadArticleElement.querySelector('section.thread div.info a.last-replies');

  if (lastRepliesAnchorElement == null) {
    if (replyCount > 50) {
      let informationLastRepliesAnchorElement = document.createElement('a');
      informationLastRepliesAnchorElement.textContent = `${localization.reply} (50)`;
      informationLastRepliesAnchorElement.classList.add('button', 'last-replies');
      informationLastRepliesAnchorElement.setAttribute('href', getBoardClassicThreadPath(boardIdAttribute, threadIdAttribute, 50));
      threadArticleElement.querySelector('section.thread div.info').appendChild(informationLastRepliesAnchorElement);
    }
  }
  else {
    if (replyCount <= 50) {
      lastRepliesAnchorElement.remove();
    }
  }
}

function createThreadArticleElement(thread, replyCollection) {
  let threadArticleElement = document.createElement('article');
  threadArticleElement.setAttribute('class', 'thread');
  threadArticleElement.setAttribute('data-boardid', thread.boardId);
  threadArticleElement.setAttribute('data-threadid', thread.postId);
  threadArticleElement.setAttribute('data-reply-count', `${thread.replyCount}`);

  if (thread.pin === true) {
    threadArticleElement.setAttribute('data-pinned', true);
  }

  let threadPostSectionElement = createPostSectionElement(thread);

  threadArticleElement.appendChild(threadPostSectionElement);

  if (replyCollection != null) {
    for (let reply of replyCollection) {
      threadArticleElement.appendChild(createPostSectionElement(reply));
    }
  }

  addOrUpdateOmittedRepliesDivElement(threadArticleElement);
  addOrUpdateLastRepliesAnchorElement(threadArticleElement);

  let afterEvent = new CustomEvent('after-create-thread-article-element-event', {
    detail: { thread: thread, element: threadArticleElement }
  });
  window.dispatchEvent(afterEvent);

  return threadArticleElement;
}

function createPostSectionElement(post) {
  let postSectionElement = document.createElement('section');

  if (post.threadId == null) {
    postSectionElement.classList.add('thread');
  }
  else {
    postSectionElement.classList.add('reply');
  }

  postSectionElement.setAttribute('data-boardid', post.boardId);
  postSectionElement.setAttribute('data-postid', post.postId);

  let informationDivElement = document.createElement('div');
  informationDivElement.classList.add('info');

  let informationOptionsInputElement = document.createElement('input');
  informationOptionsInputElement.setAttribute('type', 'checkbox');
  informationOptionsInputElement.setAttribute('id', `options-${post.boardId}${post.postId}`);
  informationDivElement.appendChild(informationOptionsInputElement);

  let informationOptionsLabelElement = document.createElement('label');
  informationOptionsLabelElement.setAttribute('for', `options-${post.boardId}${post.postId}`);
  informationOptionsLabelElement.setAttribute('title', localization.options);
  informationOptionsLabelElement.textContent = '\uE712';
  informationDivElement.appendChild(informationOptionsLabelElement);

  let optionsAsideElement = document.createElement('aside');
  optionsAsideElement.classList.add('options');

  let optionReportAnchorElement = document.createElement('a');
  optionReportAnchorElement.setAttribute('href', `/${post.boardId}/report/${post.postId}`);
  optionReportAnchorElement.setAttribute('target', '_blank');
  optionReportAnchorElement.textContent = localization.report;

  let optionDeleteAnchorElement = document.createElement('a');
  optionDeleteAnchorElement.setAttribute('href', `/${post.boardId}/delete/${post.postId}`);
  optionDeleteAnchorElement.setAttribute('target', '_blank');
  optionDeleteAnchorElement.textContent = localization.delete;

  optionsAsideElement.appendChild(optionReportAnchorElement);
  optionsAsideElement.appendChild(optionDeleteAnchorElement);

  informationDivElement.appendChild(optionsAsideElement);

  if (post.subject != null && post.subject !== '') {
    let informationSubjectSpanElement = document.createElement('span');
    informationSubjectSpanElement.classList.add('subject');
    informationSubjectSpanElement.textContent = post.subject;
    informationDivElement.appendChild(informationSubjectSpanElement);
  }

  let informationNameAnchorElement = document.createElement('a');
  informationNameAnchorElement.classList.add('name');
  informationNameAnchorElement.textContent = post.name;
  if (post.email != null && post.email !== '') {
    informationNameAnchorElement.setAttribute('href', `mailto:${post.email}`);
  }
  informationDivElement.appendChild(informationNameAnchorElement);

  if (isNullOrEmpty(post.userId) === false) {
    let informationUserIdSpanElement = document.createElement('span');
    informationUserIdSpanElement.classList.add('user-id');
    informationUserIdSpanElement.textContent = post.userId;
    informationDivElement.appendChild(informationUserIdSpanElement);
  }

  if (isNullOrEmpty(post.country) === false) {
    let informationCountrySpanElement = document.createElement('span');
    informationCountrySpanElement.classList.add('country');
    informationCountrySpanElement.classList.add(post.country.toLowerCase());
    informationCountrySpanElement.setAttribute('title', post.country);
    informationDivElement.appendChild(informationCountrySpanElement);
  }

  if (post.file === true) {
    let informationFileAnchorElement = document.createElement('a');
    informationFileAnchorElement.classList.add('file');

    if (post.fileDeleted === true) {
      informationFileAnchorElement.textContent = localization.fileDeleted;
    }
    else {
      informationFileAnchorElement.setAttribute('title', `${sizeSuffix(post.fileSize)}${post.fileWidth == null || post.fileHeight == null || post.fileWidth === 0 || post.fileHeight === 0 ? '' : ` ${post.fileWidth}x${post.fileHeight}`}${post.fileDuration == null || post.fileDuration === 0 ? '' : ` ${post.fileDuration.toFixed(2)}s`} "${post.fileNameOriginal}" (${post.fileMimeType})`);
      informationFileAnchorElement.setAttribute('href', `/boards/${post.boardId}/source/${post.fileName}`);

      let informationFileNameSpanElement = document.createElement('span');
      informationFileNameSpanElement.textContent = post.fileNameOriginal.substring(0, post.fileNameOriginal.lastIndexOf('.'));
      informationFileAnchorElement.appendChild(informationFileNameSpanElement);

      let informationFileExtensionSpanElement = document.createElement('span');
      informationFileExtensionSpanElement.textContent = post.fileNameOriginal.substring(post.fileNameOriginal.lastIndexOf('.'));
      informationFileAnchorElement.appendChild(informationFileExtensionSpanElement);
    }

    informationDivElement.appendChild(informationFileAnchorElement);
  }

  let informationCreatedTimeElement = document.createElement('time');
  informationCreatedTimeElement.setAttribute('datetime', post.creation);
  informationCreatedTimeElement.textContent = parseUtcIso8601StringToRfc3339String(post.creationLocal);
  informationDivElement.appendChild(informationCreatedTimeElement);

  let informationNumberAnchorElement = document.createElement('a');
  informationNumberAnchorElement.textContent = '#';
  if (post.threadId == null) {
    let threadPath = getBoardClassicThreadPath(post.boardId, post.postId);
    informationNumberAnchorElement.setAttribute('href', `${threadPath}#${post.postId}`);
  }
  else {
    let threadPath = getBoardClassicThreadPath(post.boardId, post.threadId);
    informationNumberAnchorElement.setAttribute('href', `${threadPath}#${post.postId}`);
  }
  informationDivElement.appendChild(informationNumberAnchorElement);

  let informationNumberReplyAnchorElement = document.createElement('a');
  informationNumberReplyAnchorElement.textContent = post.postId;
  informationNumberReplyAnchorElement.classList.add('reply');
  if (post.threadId == null) {
    let threadPath = getBoardClassicThreadPath(post.boardId, post.postId);
    informationNumberReplyAnchorElement.setAttribute('href', `${threadPath}#r${post.postId}`);
  }
  else {
    let threadPath = getBoardClassicThreadPath(post.boardId, post.threadId);
    informationNumberReplyAnchorElement.setAttribute('href', `${threadPath}#r${post.postId}`);
  }
  informationDivElement.appendChild(informationNumberReplyAnchorElement);

  if (post.threadId == null) {
    let informationReplyCountSpanElement = document.createElement('span');
    informationReplyCountSpanElement.setAttribute('class', 'reply-count icon-before');
    informationReplyCountSpanElement.textContent = post.replyCount;
    informationDivElement.appendChild(informationReplyCountSpanElement);

    if (post.replyLock === true) {
      let informationIconReplyLockSpanElement = document.createElement('span');
      informationIconReplyLockSpanElement.classList.add('icon');
      informationIconReplyLockSpanElement.textContent = '\uE72E';
      informationDivElement.appendChild(informationIconReplyLockSpanElement);
    }

    if (post.pin === true) {
      let informationIconPinSpanElement = document.createElement('span');
      informationIconPinSpanElement.classList.add('icon');
      informationIconPinSpanElement.textContent = '\uE840';
      informationDivElement.appendChild(informationIconPinSpanElement);
    }

    if (post.forceCountry === true) {
      let informationIconForceCountrySpanElement = document.createElement('span');
      informationIconForceCountrySpanElement.classList.add('icon');
      informationIconForceCountrySpanElement.textContent = '\uE128';
      informationDivElement.appendChild(informationIconForceCountrySpanElement);
    }

    if (post.forceUserId === true) {
      let informationIconForceUserIdSpanElement = document.createElement('span');
      informationIconForceUserIdSpanElement.classList.add('icon');
      informationIconForceUserIdSpanElement.textContent = '\uE125';
      informationDivElement.appendChild(informationIconForceUserIdSpanElement);
    }

    if (post.excessive != null) {
      let informationIconExcessiveSpanElement = document.createElement('span');
      informationIconExcessiveSpanElement.classList.add('icon');
      informationIconExcessiveSpanElement.textContent = '\uE107';
      informationIconExcessiveSpanElement.setAttribute('title', `${parseUtcIso8601StringToRfc3339String(post.excessive)} (UTC)`);
      informationDivElement.appendChild(informationIconExcessiveSpanElement);
    }

    let informationReplyButtonAnchorElement = document.createElement('a');
    informationReplyButtonAnchorElement.textContent = localization.reply;
    informationReplyButtonAnchorElement.classList.add('button');
    informationReplyButtonAnchorElement.setAttribute('href', getBoardClassicThreadPath(post.boardId, post.postId));
    informationDivElement.appendChild(informationReplyButtonAnchorElement);

    if (post.replyCount > 50) {
      let informationLastRepliesAnchorElement = document.createElement('a');
      informationLastRepliesAnchorElement.textContent = `${localization.reply} (50)`;
      informationLastRepliesAnchorElement.classList.add('button', 'last-replies');
      informationLastRepliesAnchorElement.setAttribute('href', getBoardClassicThreadPath(post.boardId, post.postId, 50));
      informationDivElement.appendChild(informationLastRepliesAnchorElement);
    }
  }

  postSectionElement.appendChild(informationDivElement);

  let contentDivElement = document.createElement('div');
  contentDivElement.classList.add('content');

  if (post.file === true && post.filePreview === true && post.fileDeleted === false) {
    let fileDivElement = document.createElement('div');
    fileDivElement.classList.add('file');

    fileDivElement.setAttribute('data-mime', post.fileMimeType);
    fileDivElement.setAttribute('data-spoiler', post.fileSpoiler === true);
    fileDivElement.setAttribute('data-hash', post.fileHash);

    let fileAnchorElement = document.createElement('a');
    fileAnchorElement.setAttribute('href', `/boards/${post.boardId}/source/${post.fileName}`);

    let fileImgElement = document.createElement('img');
    fileImgElement.setAttribute('alt', '');

    if (post.fileSpoiler === true) {
      if (post.threadId == null) {
        fileImgElement.setAttribute('height', boardConfiguration.threadFilePreviewHeightMaximum);
        fileImgElement.setAttribute('width', boardConfiguration.threadFilePreviewWidthMaximum);
      }
      else {
        fileImgElement.setAttribute('height', boardConfiguration.replyFilePreviewHeightMaximum);
        fileImgElement.setAttribute('width', boardConfiguration.replyFilePreviewWidthMaximum);
      }

      fileImgElement.setAttribute('src', '/img/spoiler.svg');
      fileImgElement.setAttribute('data-preview-src', `/boards/${post.boardId}/preview/${post.filePreviewName}`);
      fileImgElement.setAttribute('data-preview-height', post.filePreviewHeight);
      fileImgElement.setAttribute('data-preview-width', post.filePreviewWidth);
    }
    else {
      fileImgElement.setAttribute('height', post.filePreviewHeight);
      fileImgElement.setAttribute('width', post.filePreviewWidth);
      fileImgElement.setAttribute('src', `/boards/${post.boardId}/preview/${post.filePreviewName}`);
    }

    fileAnchorElement.appendChild(fileImgElement);
    fileDivElement.appendChild(fileAnchorElement);

    contentDivElement.appendChild(fileDivElement);
  }

  let messageDivElement = document.createElement('div');
  messageDivElement.classList.add('message');

  if (post.message != null && post.message !== '') {
    messageDivElement.innerHTML = post.message;
  }

  contentDivElement.appendChild(messageDivElement);
  postSectionElement.appendChild(contentDivElement);

  let afterEvent = new CustomEvent('after-create-post-section-element-event', {
    detail: { post: post, element: postSectionElement }
  });
  window.dispatchEvent(afterEvent);

  return postSectionElement;
}

function sizeSuffix(value) {
  let sizeSuffixArray = ['B', 'KiB', 'MiB', 'GiB', 'TiB', 'PiB', 'EiB', 'ZiB', 'YiB'];

  if (value < 0) {
    return `-${sizeSuffix(-value)}`;
  }
  if (value === 0) {
    return `0.00 ${sizeSuffixArray[0]}`;
  }

  let magnitude = parseInt(Math.log(value) / Math.log(1024), 10);
  let adjustedSize = value / (1 << (magnitude * 10));

  return `${adjustedSize.toFixed(2)} ${sizeSuffixArray[magnitude]}`;
}

function addMarkup(markup, replace = false) {
  let textareaElement = document.querySelector('section.post textarea[name=message]');

  if (textareaElement == null) {
    return;
  }

  let startPosition = textareaElement.selectionStart;
  let endPosition = textareaElement.selectionEnd;

  if (replace === true) {
    if (startPosition === endPosition) {
      textareaElement.value = textareaElement.value.substring(0, startPosition) + markup + textareaElement.value.substring(endPosition, textareaElement.value.length);
      textareaElement.selectionStart = startPosition + (markup.length);
      textareaElement.selectionEnd = startPosition + (markup.length);
    }
    else {
      textareaElement.value = textareaElement.value.substring(0, startPosition) + markup + textareaElement.value.substring(endPosition, textareaElement.value.length);
      textareaElement.selectionStart = startPosition;
      textareaElement.selectionEnd = startPosition + (markup.length);
    }
  }
  else {
    if (startPosition === endPosition) {
      textareaElement.value = textareaElement.value.substring(0, startPosition) + markup + markup + textareaElement.value.substring(endPosition, textareaElement.value.length);
      textareaElement.selectionStart = startPosition + (markup.length);
      textareaElement.selectionEnd = startPosition + (markup.length);
    }
    else {
      textareaElement.value = textareaElement.value.substring(0, startPosition) + markup + textareaElement.value.substring(startPosition, endPosition) + markup + textareaElement.value.substring(endPosition, textareaElement.value.length);
      textareaElement.selectionStart = startPosition;
      textareaElement.selectionEnd = endPosition + (markup.length * 2);
    }
  }
  textareaElement.focus();
}

function createCheckboxSettingElement(name, checked, type, listener) {
  let settingDivElement = document.createElement('div');
  settingDivElement.setAttribute('class', 'setting');

  let settingH5Element = document.createElement('h5');
  settingH5Element.textContent = name;
  settingDivElement.appendChild(settingH5Element);

  let settingLabelElement = document.createElement('label');
  settingLabelElement.classList.add('checkbox');

  let settingInputElement = document.createElement('input');
  settingInputElement.setAttribute('type', 'checkbox');
  if (checked === true) {
    settingInputElement.checked = true;
  }
  settingInputElement.addEventListener(type, listener);
  settingLabelElement.appendChild(settingInputElement);

  let settingTrueSpanElement = document.createElement('span');
  settingTrueSpanElement.classList.add('true');
  settingTrueSpanElement.textContent = localization.yes;
  settingLabelElement.appendChild(settingTrueSpanElement);

  let settingFalseSpanElement = document.createElement('span');
  settingFalseSpanElement.classList.add('false');
  settingFalseSpanElement.textContent = localization.no;
  settingLabelElement.appendChild(settingFalseSpanElement);

  settingDivElement.appendChild(settingLabelElement);

  return settingDivElement;
}

function createInputSettingElement(name, value, type, listener) {
  let settingDivElement = document.createElement('div');
  settingDivElement.setAttribute('class', 'setting');

  let settingH5Element = document.createElement('h5');
  settingH5Element.textContent = name;
  settingDivElement.appendChild(settingH5Element);

  let settingInputElement = document.createElement('input');
  settingInputElement.setAttribute('type', 'text');
  settingInputElement.value = value;
  settingInputElement.addEventListener(type, listener);

  settingDivElement.appendChild(settingInputElement);

  return settingDivElement;
}

function createTextAreaSettingElement(name, value, type, listener) {
  let settingDivElement = document.createElement('div');
  settingDivElement.setAttribute('class', 'setting');

  let settingH5Element = document.createElement('h5');
  settingH5Element.textContent = name;
  settingDivElement.appendChild(settingH5Element);

  let settingTextareaElement = document.createElement('textarea');
  settingTextareaElement.value = value;
  settingTextareaElement.addEventListener(type, listener);

  settingDivElement.appendChild(settingTextareaElement);

  return settingDivElement;
}

function createProgressSettingElement(name, value, minimum, maximum, type, listener) {
  let settingDivElement = document.createElement('div');
  settingDivElement.setAttribute('class', 'setting');

  let settingH5Element = document.createElement('h5');
  settingH5Element.textContent = name;
  settingDivElement.appendChild(settingH5Element);

  let settingProgressElement = document.createElement('progress');
  settingProgressElement.setAttribute('value', value);
  settingProgressElement.setAttribute('min', minimum);
  settingProgressElement.setAttribute('max', maximum);
  settingProgressElement.addEventListener(type, listener);

  settingDivElement.appendChild(settingProgressElement);

  return settingDivElement;
}

function createInputRangeSettingElement(name, value, minimum, maximum, step, type, listener) {
  let settingDivElement = document.createElement('div');
  settingDivElement.setAttribute('class', 'setting');

  let settingH5Element = document.createElement('h5');
  settingH5Element.textContent = name;
  settingDivElement.appendChild(settingH5Element);

  let settingInputElement = document.createElement('input');
  settingInputElement.type = 'range';
  settingInputElement.min = minimum;
  settingInputElement.max = maximum;
  settingInputElement.step = step;
  settingInputElement.value = value;
  settingInputElement.addEventListener(type, listener);

  settingDivElement.appendChild(settingInputElement);

  return settingDivElement;
}
