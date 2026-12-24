import { createApp, watchEffect } from 'vue';

import { registerAccessDirective } from '@vben/access';
import { registerLoadingDirective } from '@vben/common-ui/es/loading';
import { preferences } from '@vben/preferences';
import { initStores, useAccessStore } from '@vben/stores';
import '@vben/styles';
import '@vben/styles/antd';

import { userManager } from '@abp/core';
import { useTitle } from '@vueuse/core';

import { $t, setupI18n } from '#/locales';

import { initComponentAdapter } from './adapter/component';
import { initSetupVbenForm } from './adapter/form';
import { initRequestClient } from './adapter/request';
import App from './app.vue';
import { router } from './router';

import './styles/index.css';

async function bootstrap(namespace: string) {
  // 初始化组件适配器
  await initComponentAdapter();

  // 初始化表单组件
  await initSetupVbenForm();

  // 初始化axios
  initRequestClient();

  // // 设置弹窗的默认配置
  // setDefaultModalProps({
  //   fullscreenButton: false,
  // });
  // // 设置抽屉的默认配置
  // setDefaultDrawerProps({
  //   zIndex: 1020,
  // });

  const app = createApp(App);

  // 注册v-loading指令
  registerLoadingDirective(app, {
    loading: 'loading', // 在这里可以自定义指令名称，也可以明确提供false表示不注册这个指令
    spinning: 'spinning',
  });

  // 配置 pinia-tore
  await initStores(app, { namespace });

  const accessStore = useAccessStore();

  function syncOAuthSession(user: {
    access_token?: null | string;
    refresh_token?: null | string;
    token_type?: null | string;
  }) {
    if (!accessStore.accessToken || !user.access_token || !user.token_type) {
      return;
    }

    const accessToken = `${user.token_type} ${user.access_token}`;
    if (accessStore.accessToken !== accessToken) {
      accessStore.setAccessToken(accessToken);
    }

    if (user.refresh_token && accessStore.refreshToken !== user.refresh_token) {
      accessStore.setRefreshToken(user.refresh_token);
    }
  }

  userManager.events.addUserLoaded(syncOAuthSession);

  try {
    const currentUser = await userManager.getUser();
    if (currentUser) {
      syncOAuthSession(currentUser);
    }
  } catch (error) {
    console.warn('Failed to restore OIDC session:', error);
  }

  // 国际化 i18n 配置
  await setupI18n(app);

  // 安装权限指令
  registerAccessDirective(app);

  // 初始化 tippy
  const { initTippy } = await import('@vben/common-ui/es/tippy');
  initTippy(app);

  // 配置路由及路由守卫
  app.use(router);

  // 配置Motion插件
  const { MotionPlugin } = await import('@vben/plugins/motion');
  app.use(MotionPlugin);

  // 动态更新标题
  watchEffect(() => {
    if (preferences.app.dynamicTitle) {
      const routeTitle = router.currentRoute.value.meta?.title;
      const pageTitle =
        (routeTitle ? `${$t(routeTitle)} - ` : '') + preferences.app.name;
      useTitle(pageTitle);
    }
  });

  app.mount('#app');
}

export { bootstrap };
