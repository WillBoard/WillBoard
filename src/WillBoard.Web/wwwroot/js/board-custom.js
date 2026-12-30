const customCssConfigurationKey = 'custom-css';
const customJsConfigurationKey = 'custom-js';

let customCssConfiguration = {
  value: ''
};

let customJsConfiguration = {
  value: ''
};

if (localStorage.getItem(customCssConfigurationKey) == null) {
  localStorage.setItem(customCssConfigurationKey, JSON.stringify(customCssConfiguration));
}
else {
  customCssConfiguration = JSON.parse(localStorage.getItem(customCssConfigurationKey));
}

if (localStorage.getItem(customJsConfigurationKey) == null) {
  localStorage.setItem(customJsConfigurationKey, JSON.stringify(customJsConfiguration));
}
else {
  customJsConfiguration = JSON.parse(localStorage.getItem(customJsConfigurationKey));
}

function updateValueCustomCssConfiguration(event) {
  customCssConfiguration.value = event.currentTarget.value;
  localStorage.setItem(customCssConfigurationKey, JSON.stringify(customCssConfiguration));
  document.querySelector('body style[data-custom=css]').innerHTML = customCssConfiguration.value;
}

function updateValueCustomJsConfiguration(event) {
  customJsConfiguration.value = event.currentTarget.value;
  localStorage.setItem(customJsConfigurationKey, JSON.stringify(customJsConfiguration));
  document.querySelector('body script[data-custom=js]').innerHTML = customJsConfiguration.value;
}

document.addEventListener('DOMContentLoaded', function (event) {
  document.querySelector('aside .settings').appendChild(createTextAreaSettingElement('Custom CSS', customCssConfiguration.value, 'input', updateValueCustomCssConfiguration));
  document.querySelector('aside .settings').appendChild(createTextAreaSettingElement('Custom JS', customJsConfiguration.value, 'input', updateValueCustomJsConfiguration));

  let customStyleElement = document.createElement('style');
  customStyleElement.setAttribute('data-custom', 'css');
  customStyleElement.innerHTML = customCssConfiguration.value;
  document.querySelector('body').appendChild(customStyleElement);

  let customScriptElement = document.createElement('script');
  customScriptElement.setAttribute('data-custom', 'js');
  customScriptElement.innerHTML = customJsConfiguration.value;
  document.querySelector('body').appendChild(customScriptElement);
});
