<script lang="ts" setup>
import { computed, onMounted, watch } from 'vue';
import { useRouter } from 'vue-router';

import { AuthenticationLoginExpiredModal } from '@vben/common-ui';
import { useWatermark } from '@vben/hooks';
import {
  BasicLayout,
  LockScreen,
  Notification,
  UserDropdown,
} from '@vben/layouts';
import { preferences } from '@vben/preferences';
import { useAccessStore, useUserStore } from '@vben/stores';

import { RoleConstants } from '@abp/core';

import { $t } from '#/locales';
import { useAuthStore, useNotificationStore } from '#/store';
import LoginForm from '#/views/_core/authentication/login.vue';

const router = useRouter();
const userStore = useUserStore();
const authStore = useAuthStore();
const accessStore = useAccessStore();
const notificationStore = useNotificationStore();
const { destroyWatermark, updateWatermark } = useWatermark();

const menus = computed(() => [
  {
    handler: () => {
      router.push('/profile');
    },
    icon: 'lucide:user',
    text: $t('page.auth.profile'),
  },
]);

const avatar = computed(() => {
  return userStore.userInfo?.avatar ?? preferences.app.defaultAvatar;
});

const description = computed(() => userStore.userInfo?.email ?? '');

const rolePriority = [
  { key: RoleConstants.Admin, labelKey: 'page.role.admin' },
  { key: RoleConstants.Dispatcher, labelKey: 'page.role.dispatcher' },
  { key: RoleConstants.Auditor, labelKey: 'page.role.auditor' },
  { key: RoleConstants.Supervisor, labelKey: 'page.role.supervisor' },
  { key: RoleConstants.Tester, labelKey: 'page.role.tester' },
  {
    key: RoleConstants.ProjectSupervisor,
    labelKey: 'page.role.projectSupervisor',
  },
  {
    key: RoleConstants.RegionalManager,
    labelKey: 'page.role.regionalManager',
  },
  { key: RoleConstants.Guest, labelKey: 'page.role.guest' },
] as const;

const primaryRoleLabel = computed(() => {
  const roles = new Set(userStore.userInfo?.roles ?? []);
  const primaryRole = rolePriority.find(({ key }) => roles.has(key));
  return primaryRole ? $t(primaryRole.labelKey) : '';
});

async function handleLogout() {
  await authStore.logout(false);
}

function handleNoticeClear() {
  void notificationStore.clear();
}

function handleViewAll() {
  router.push({
    path: '/business/notifications/my-message',
    query: { read: 'false' },
  });
}

function handleViewBroadcastAll() {
  router.push({
    path: '/business/notifications/my-broadcast',
    query: { read: 'false' },
  });
}

onMounted(() => {
  void notificationStore.refresh();
});

watch(
  () => ({
    enable: preferences.app.watermark,
    content: preferences.app.watermarkContent,
  }),
  async ({ enable, content }) => {
    if (enable) {
      await updateWatermark({
        content:
          content ||
          `${userStore.userInfo?.username} - ${userStore.userInfo?.realName}`,
      });
    } else {
      destroyWatermark();
    }
  },
  {
    immediate: true,
  },
);
</script>

<template>
  <BasicLayout @clear-preferences-and-logout="handleLogout">
    <template #user-dropdown>
      <UserDropdown
        :avatar
        :menus
        :text="userStore.userInfo?.realName"
        :description
        show-name
        @logout="handleLogout"
      >
        <template #nameSuffix>
          <span
            v-if="primaryRoleLabel"
            class="hidden shrink-0 rounded-full border border-foreground/20 bg-foreground/10 px-2 py-0.5 text-[11px] font-medium leading-4 text-foreground/80 lg:inline-flex"
          >
            {{ primaryRoleLabel }}
          </span>
        </template>
        <template #tagText>
          <span
            v-if="primaryRoleLabel"
            class="ml-2 rounded-full bg-foreground/5 px-2 py-0.5 text-xs font-normal text-muted-foreground"
          >
            {{ primaryRoleLabel }}
          </span>
        </template>
      </UserDropdown>
    </template>
    <template #notification>
      <Notification
        :broadcasts="notificationStore.broadcasts"
        :dot="notificationStore.showDot"
        :notifications="notificationStore.notifications"
        :removable="false"
        @clear="handleNoticeClear"
        @clear-broadcasts="notificationStore.clearBroadcasts"
        @read="(item) => item.id && notificationStore.markRead(item.id)"
        @read-broadcast="
          (item) => item.id && notificationStore.markBroadcastRead(item.id)
        "
        @remove-broadcast="
          (item) => item.id && notificationStore.removeBroadcast(item.id)
        "
        @view-broadcast-all="handleViewBroadcastAll"
        @view-all="handleViewAll"
      />
    </template>
    <template #extra>
      <AuthenticationLoginExpiredModal
        v-model:open="accessStore.loginExpired"
        :avatar
      >
        <LoginForm />
      </AuthenticationLoginExpiredModal>
    </template>
    <template #lock-screen>
      <LockScreen :avatar @to-login="handleLogout" />
    </template>
  </BasicLayout>
</template>
