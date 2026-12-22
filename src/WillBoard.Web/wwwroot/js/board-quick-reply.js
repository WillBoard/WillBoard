const quickReplyConfigurationKey = 'quick-reply';

let quickReplyConfiguration = {
  availability: true
};

let quickReplyState = false;

if (localStorage.getItem(quickReplyConfigurationKey) == null) {
  localStorage.setItem(quickReplyConfigurationKey, JSON.stringify(quickReplyConfiguration));
}
else {
  quickReplyConfiguration = JSON.parse(localStorage.getItem(quickReplyConfigurationKey));
}

function updateAvailabilityQuickReplyConfiguration(event) {
  quickReplyConfiguration.availability = event.target.checked;
  localStorage.setItem(quickReplyConfigurationKey, JSON.stringify(quickReplyConfiguration));
}

document.addEventListener('DOMContentLoaded', function (event) {
  document.querySelector('aside .settings').appendChild(createCheckboxSettingElement('Quick reply', quickReplyConfiguration.availability, 'change', updateAvailabilityQuickReplyConfiguration));

  if (quickReplyConfiguration.availability == null || quickReplyConfiguration.availability === false) {
    return;
  }

  if (viewConfiguration.boardViewType !== boardViewType.classicBoard) {
    return;
  }

  let replyAnchorElementCollection = document.querySelectorAll('section > .info > a.reply');
  for (let replyAnchorElement of replyAnchorElementCollection) {
    replyAnchorElement.addEventListener('click', activateQuickReply);
  }

  window.addEventListener('after-create-post-section-element-event', function (event) {
    let postSectionElement = event.detail.element;
    let replyAnchorElement = postSectionElement.querySelector('section > .info > a.reply');
    replyAnchorElement.addEventListener('click', activateQuickReply);
  }, false);
});

function recalculateCloseQuickReply() {
  let postFormElement = document.querySelector('section.post form');
  let submitInputElement = postFormElement.querySelector('input[type=submit]');

  if (submitInputElement == null) {
    return;
  }

  let closeQuickReplyAsideElement = postFormElement.querySelector('aside.close-quick');

  if (closeQuickReplyAsideElement == null) {
    return;
  }

  closeQuickReplyAsideElement.style.cssText = `right: ${submitInputElement.offsetWidth - 40}px;`;
}

function activateQuickReply(event) {
  let threadArticleElement = event.target.closest('article.thread');
  let boardId = threadArticleElement.getAttribute('data-boardid');
  let threadId = threadArticleElement.getAttribute('data-threadid');

  if (quickReplyState === true) {
    removeQuickReply(false);
    activateQuickReply(event);
    return;
  }

  quickReplyState = true;

  let postFormElement = document.querySelector('section.post form');
  let submitInputElement = document.querySelector('section.post input[type=submit]');

  submitInputElement.classList.add('fast');
  submitInputElement.value = `${localization.replyIn} ${boardId}/${threadId}`;

  document.querySelector('section.post form input[name=threadId]').setAttribute('value', threadId);
  document.querySelector('section.post form input[name=boardId]').setAttribute('value', boardId);

  let closeQuickReplyAsideElement = document.createElement('aside');
  closeQuickReplyAsideElement.classList.add('close-quick');
  closeQuickReplyAsideElement.style.cssText = `right: ${submitInputElement.offsetWidth - 40}px;`;
  closeQuickReplyAsideElement.innerText = '\uE711';
  closeQuickReplyAsideElement.addEventListener('click', function (event) {
    removeQuickReply();
  });

  postFormElement.appendChild(closeQuickReplyAsideElement);

  checkVerificationAsync();
  updatePostForm();

  event.preventDefault();
}

function removeQuickReply(verification = true) {
  quickReplyState = false;
  document.querySelector('section.post input[type=submit]').value = localization.newThread;
  document.querySelector('section.post input[type=submit]').classList.remove('fast');
  document.querySelector('section.post form').removeChild(document.querySelector('section.post form aside.close-quick'));
  document.querySelector('section.post form input[name=threadId]').removeAttribute('value');
  document.querySelector('section.post form input[name=boardId]').setAttribute('value', boardConfiguration.boardId);

  if (verification === true) {
    checkVerificationAsync();
  }
  updatePostForm();
}

async function checkVerificationAsync() {
  let boardId = document.querySelector('section.post form input[name=boardId]').getAttribute('value');
  let thread = true;

  if (document.querySelector('section.post form input[name=threadId]').getAttribute('value') != null) {
    thread = false;
  }

  let verification = await getVerificationAsync(boardId, thread);

  if (verification === true) {
    if (document.querySelector('section.post form tr.captcha.hide') != null) {
      document.querySelector('section.post form tr.captcha').classList.remove('hide');
    }
  }
  else {
    if (document.querySelector('section.post form tr.captcha') != null) {
      document.querySelector('section.post form tr.captcha').classList.add('hide');
    }
  }
}

async function updatePostForm() {
  let postFormElement = document.querySelector('section.post form');
  let postFormTbodyElement = postFormElement.querySelector('table tbody');

  let reply = document.querySelector('section.post form input[name=threadId]').getAttribute('value') != null;

  let fieldCollection = boardConfiguration.fieldCollection[reply === true ? 'reply' : 'thread'];

  for (let field of fieldCollection) {
    let fieldTrElement = postFormTbodyElement.querySelector(`tr[data-field='${field.name}']`);
    if (field.availability === true) {
      if (fieldTrElement == null) {
        postFormTbodyElement.insertAdjacentElement('afterbegin', createField(field));
      }
      else {
        updateField(field, fieldTrElement);
      }
    }
    else {
      if (fieldTrElement != null) {
        fieldTrElement.remove();
      }
    }
  }
}

function updateField(field, fieldTrElement) {
  if (field.name === 'subject' || field.name === 'name' || field.name === 'email' || field.name === 'password') {
    let fieldInputElement = fieldTrElement.querySelector('input');
    fieldInputElement.setAttribute('maxlength', field.lengthMaximum);
    fieldInputElement.setAttribute('minlength', field.lengthMinimum);
    if (fieldInputElement.hasAttribute('required') === true) {
      if (field.requirement === false) {
        fieldInputElement.removeAttribute('required');
      }
    }
    else {
      if (field.requirement === true) {
        fieldInputElement.setAttribute('required', '');
      }
    }
  }
  if (field.name === 'message') {
    let fieldTextareaElement = fieldTrElement.querySelector('textarea');
    fieldTextareaElement.setAttribute('maxlength', field.lengthMaximum);
    fieldTextareaElement.setAttribute('minlength', field.lengthMinimum);
    if (fieldTextareaElement.hasAttribute('required') === true) {
      if (field.requirement === false) {
        fieldTextareaElement.removeAttribute('required');
      }
    }
    else {
      if (field.requirement === true) {
        fieldTextareaElement.setAttribute('required', '');
      }
    }
  }
  if (field.name === 'file') {
    let fieldInputElement = fieldTrElement.querySelector('input');
    fieldInputElement.setAttribute('accept', field.typeCollection);
    if (fieldInputElement.hasAttribute('required') === true) {
      if (field.requirement === false) {
        fieldInputElement.removeAttribute('required');
      }
    }
    else {
      if (field.requirement === true) {
        fieldInputElement.setAttribute('required', '');
      }
    }
  }
}

function createField(field) {
  let fieldTrElement = document.createElement('tr');
  fieldTrElement.setAttribute('data-field', field.name);

  if (field.name === 'subject' || field.name === 'name' || field.name === 'email' || field.name === 'password') {
    let fieldThElement = document.createElement('th');
    let fieldLabelElement = document.createElement('label');
    fieldLabelElement.setAttribute('for', field.name);
    fieldLabelElement.textContent = localization[field.name];
    fieldThElement.appendChild(fieldLabelElement);
    fieldTrElement.appendChild(fieldThElement);

    let fieldTdElement = document.createElement('td');
    let fieldInputElement = document.createElement('input');
    fieldInputElement.type = field.name === 'password' ? 'password' : 'text';
    fieldInputElement.name = field.name;
    fieldInputElement.id = field.name;
    fieldInputElement.maxLength = field.lengthMaximum;
    fieldInputElement.minLength = field.lengthMinimum;
    fieldInputElement.required = field.requirement;
    if (field.name === 'password') {
      fieldInputElement.value = passwordConfiguration.value;
    }
    fieldTdElement.appendChild(fieldInputElement);
    fieldTrElement.appendChild(fieldTdElement);
  }
  if (field.name === 'message') {
    let fieldTdElement = document.createElement('td');
    fieldTdElement.setAttribute('colspan', '2');
    let fieldTextareaElement = document.createElement('textarea');
    fieldTextareaElement.setAttribute('name', field.name);
    fieldTextareaElement.setAttribute('placeholder', localization[field.name]);
    fieldTextareaElement.setAttribute('minlength', field.lengthMinimum);
    fieldTextareaElement.setAttribute('maxlength', field.lengthMaximum);
    fieldTextareaElement.required = field.requirement;
    fieldTdElement.appendChild(fieldTextareaElement);
    fieldTrElement.appendChild(fieldTdElement);
  }
  if (field.name === 'file') {
    let fieldTdElement = document.createElement('td');
    fieldTdElement.setAttribute('colspan', '2');
    let fieldInputElement = document.createElement('input');
    fieldInputElement.setAttribute('type', field.name);
    fieldInputElement.setAttribute('name', field.name);
    fieldInputElement.setAttribute('id', field.name);
    fieldInputElement.setAttribute('accept', field.typeCollection);
    fieldInputElement.required = field.requirement;
    fieldTdElement.appendChild(fieldInputElement);
    fieldTrElement.appendChild(fieldTdElement);
  }

  return fieldTrElement;
}
