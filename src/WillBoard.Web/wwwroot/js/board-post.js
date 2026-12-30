document.addEventListener('DOMContentLoaded', function (event) {
  let submitInputElementCollection = document.querySelectorAll('section.post input[type=submit]');
  for (let submitInputElement of submitInputElementCollection) {
    submitInputElement.addEventListener('click', postAsynchronous);
  }

  if (viewConfiguration.boardViewType === boardViewType.classicThread) {
    let indexOfReplyNumber = window.location.href.lastIndexOf('#r');
    if (indexOfReplyNumber !== -1) {
      let replyNumber = window.location.href.substring(indexOfReplyNumber + 2);
      if (replyNumber !== '') {
        addMarkup(`>>${replyNumber}\n`, true);
      }
    }
  }

  if (viewConfiguration.boardViewType === boardViewType.classicBoard || viewConfiguration.boardViewType === boardViewType.classicThread) {
    if (viewConfiguration.boardViewType === boardViewType.classicBoard && fastReplyConfiguration.availability === false && quickReplyConfiguration.availability === false) {
      return;
    }

    let replyAnchorElementCollection = document.querySelectorAll('section > .info > a.reply');
    for (let replyAnchorElement of replyAnchorElementCollection) {
      replyAnchorElement.addEventListener('click', activateReply);
    }

    window.addEventListener('after-create-post-section-element-event', function (event) {
      let postSectionElement = event.detail.element;
      let replyAnchorElement = postSectionElement.querySelector('section > .info > a.reply');
      replyAnchorElement.addEventListener('click', activateReply);
    }, false);
  }
});

function postAsynchronous(event) {
  let submitInputElement = event.currentTarget;
  let postFormElement = submitInputElement.form;

  let validity = postFormElement.reportValidity();
  if (validity === true) {
    submitInputElement.disabled = true;
    let submitInputElementInitialValue = submitInputElement.value;

    let formData = new FormData(postFormElement);
    let xmlHttpRequest = new XMLHttpRequest();

    xmlHttpRequest.addEventListener('readystatechange', handleReadyStateChange.bind(this, submitInputElement, submitInputElementInitialValue), false);
    xmlHttpRequest.upload.addEventListener('progress', updateUploadProgress.bind(this, submitInputElement), false);

    let boardId = postFormElement.querySelector('input[name=boardId]').value;
    let path = getApiPostPath(boardId);

    xmlHttpRequest.open(postFormElement.method, path);
    xmlHttpRequest.setRequestHeader('Accept', 'application/json');
    xmlHttpRequest.send(formData);
  }

  event.preventDefault();
}

function handleReadyStateChange(submitInputElement, submitInputElementInitialValue, event) {
  let xmlHttpRequest = event.currentTarget;
  let error = false;

  if (xmlHttpRequest.readyState === 4) {
    try {
      let response = JSON.parse(xmlHttpRequest.responseText);

      if (response.error != null) {
        if (response.error.message !== '' && response.error.code !== '') {
          alert(`${response.error.message}\n(${response.error.code})`);
          console.error(`${response.error.message} (${response.error.code}) with status ${response.error.status}`, response.error);
        }
        else {
          alert(`Error with status ${response.error.status}`);
          console.error(`Error with status ${response.error.status}`, response.error);
        }

        error = true;
        submitInputElement.value = submitInputElementInitialValue;

        if (quickReplyState === true) {
          recalculateCloseQuickReply();
        }
      }

      if (response.data != null) {
        clearPostFormFields();

        if (viewConfiguration.boardViewType === boardViewType.classicBoard || viewConfiguration.boardViewType === boardViewType.classicThread) {
          if (synchronizationEnabled === false) {
            if (response.data.threadId == null) {
              window.location.href = getBoardClassicThreadPath(response.data.boardId, response.data.postId);
            }
            else {
              window.location.href = `${getBoardClassicThreadPath(response.data.boardId, response.data.threadId)}#${response.data.postId}`;

              if (viewConfiguration.boardViewType === boardViewType.classicThread) {
                window.location.reload();
              }
            }
          }
          else {
            if (viewConfiguration.boardViewType === boardViewType.classicThread) {
              window.scrollTo(0, document.body.scrollHeight);
            }
          }
        }

        switch (viewConfiguration.boardViewType) {
          case boardViewType.classicBoard:
            submitInputElement.value = localization.newThread;
            break;
          case boardViewType.classicThread:
            submitInputElement.value = localization.reply;
            break;
        }
      }
    }
    catch (exception) {
      alert(`Unknown error with status ${xmlHttpRequest.status}`);
      console.error(`Unknown error with status ${xmlHttpRequest.status}`, xmlHttpRequest.responseText, exception);

      error = true;
      submitInputElement.value = submitInputElementInitialValue;

      if (quickReplyState === true) {
        recalculateCloseQuickReply();
      }
    }

    submitInputElement.disabled = false;

    if (error === false && quickReplyState === true) {
      removeQuickReply();
    }
    else {
      checkVerificationAsync();
    }

    switch (boardConfiguration.fieldVerificationType) {
      case verificationType.classicCaptcha:
        resetClassicCaptcha();
        break;
      case verificationType.reCaptcha:
        grecaptcha.reset();
        break;
      case verificationType.turnstile:
        window.turnstile.reset();
        break;
    }
  }
}

function updateUploadProgress(submitInputElement, event) {
  if (event.lengthComputable === true) {
    let progress = `${((event.loaded / event.total) * 100).toFixed(0)}%`;
    submitInputElement.value = progress;
    if (quickReplyState === true) {
      document.querySelector('section.post form aside.close-quick').style.cssText = `right: ${submitInputElement.offsetWidth - 40}px;`;
    }
  }
}

function clearPostFormFields() {
  let fieldElementCollection = document.querySelectorAll('section.post table tr[data-field]');
  for (let fieldElement of fieldElementCollection) {
    if (fieldElement.getAttribute('data-field') !== 'password' &&
      fieldElement.getAttribute('data-field') !== 'options' &&
      fieldElement.getAttribute('data-field') !== 'captcha') {
      let fieldControlElement = fieldElement.querySelector('input, textarea');
      if (fieldControlElement != null) {
        fieldControlElement.value = '';
      }
    }

    if (fieldElement.getAttribute('data-field') === 'options') {
      let optionElementCollection = fieldElement.querySelectorAll('input[type=checkbox]');
      for (let optionElement of optionElementCollection) {
        optionElement.checked = false;
      }
    }
  }
}

function activateReply(event) {
  addMarkup(`>>${event.target.textContent}\n`, true);
  event.preventDefault();
}
