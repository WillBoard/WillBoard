const themeConfigurationKey = 'theme';

let themeConfiguration = {
  value: 'main'
};

if (localStorage.getItem(themeConfigurationKey) == null) {
  localStorage.setItem(themeConfigurationKey, JSON.stringify(themeConfiguration));
}
else {
  themeConfiguration = JSON.parse(localStorage.getItem(themeConfigurationKey));

  let theme = boardConfiguration.cssThemeCollection[themeConfiguration.value];

  if (theme == null) {
    themeConfiguration.value = 'main';
    localStorage.setItem(themeConfigurationKey, JSON.stringify(themeConfiguration));
  }
  else {
    updateTheme(theme);
  }
}

function updateValueThemeConfiguration(event) {
  themeConfiguration.value = event.currentTarget.value;
  localStorage.setItem(themeConfigurationKey, JSON.stringify(themeConfiguration));

  updateTheme(boardConfiguration.cssThemeCollection[themeConfiguration.value]);
}

document.addEventListener('DOMContentLoaded', function (event) {
  let themeSelectElement = document.createElement('select');
  for (let themeId in boardConfiguration.cssThemeCollection) {
    let themeOptionElement = document.createElement('option');
    themeOptionElement.setAttribute('value', themeId);
    themeOptionElement.innerText = boardConfiguration.cssThemeCollection[themeId].name;
    if (themeId === themeConfiguration.value) {
      themeOptionElement.setAttribute('selected', true);
    }
    themeSelectElement.appendChild(themeOptionElement);
  }

  themeSelectElement.addEventListener('change', updateValueThemeConfiguration);

  let themeSettingElement = document.createElement('div');
  themeSettingElement.setAttribute('class', 'setting');

  let h5Element = document.createElement('h5');
  h5Element.textContent = 'Theme';

  themeSettingElement.appendChild(h5Element);
  themeSettingElement.appendChild(themeSelectElement);

  document.querySelector('aside .settings').appendChild(themeSettingElement);
});

function updateTheme(theme) {
  let currentThemeLinkElement = document.head.querySelector('link[data-theme=true]');

  if (theme.path === '') {
    if (currentThemeLinkElement != null) {
      currentThemeLinkElement.remove();
    }

    return;
  }

  if (currentThemeLinkElement != null) {
    currentThemeLinkElement.setAttribute('href', theme.path);
    return;
  }

  let themeLinkElement = document.createElement('link');
  themeLinkElement.setAttribute('href', theme.path);
  themeLinkElement.setAttribute('rel', 'stylesheet');
  themeLinkElement.setAttribute('type', 'text/css');
  themeLinkElement.setAttribute('data-theme', 'true');
  document.head.appendChild(themeLinkElement);
}
