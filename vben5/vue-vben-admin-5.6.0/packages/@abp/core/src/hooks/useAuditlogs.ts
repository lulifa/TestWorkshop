import { computed } from 'vue';

import { useLocalization } from '@abp/core';

import { ChangeType } from '../types/system/entitychanges';

export function useAuditlogs() {
  const { L } = useLocalization(['AbpAuditLogging', 'AbpUi']);

  const changeTypeColorMap = {
    [ChangeType.Created]: { color: 'success', value: L('Created') },
    [ChangeType.Deleted]: { color: 'error', value: L('Deleted') },
    [ChangeType.Updated]: { color: 'processing', value: L('Updated') },
  };

  const methodColorMap: { [key: string]: string } = {
    DELETE: 'red',
    GET: 'cyan',
    OPTIONS: 'default',
    PATCH: 'purple',
    POST: 'blue',
    PUT: 'orange',
  };
  const getChangeTypeColor = computed(() => {
    return (changeType: ChangeType) => changeTypeColorMap[changeType].color;
  });
  const getChangeTypeValue = computed(() => {
    return (changeType: ChangeType) => changeTypeColorMap[changeType].value;
  });
  const getHttpMethodColor = computed(() => {
    return (method?: string) => {
      return method ? methodColorMap[method] : '';
    };
  });
  const getHttpStatusCodeColor = computed(() => {
    return (statusCode?: number) => {
      if (!statusCode) {
        return '';
      }
      if (statusCode >= 200 && statusCode < 300) {
        return 'success';
      }
      if (statusCode >= 300 && statusCode < 400) {
        return 'processing';
      }
      if (statusCode >= 400 && statusCode < 500) {
        return 'warning';
      }
      if (statusCode >= 500) {
        return 'error';
      }
      return 'default';
    };
  });

  return {
    getChangeTypeColor,
    getChangeTypeValue,
    getHttpMethodColor,
    getHttpStatusCodeColor,
  };
}
