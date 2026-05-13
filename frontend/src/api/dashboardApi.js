import axiosClient from './axiosClient';

export const dashboardApi = {
  getCurrentDashboard: (roleName, periodType = 'MONTHLY') => {
    return axiosClient.get(`/dashboard-periods/current`, {
      params: { roleName, periodType }
    });
  },
  
  rebuildDashboard: (roleName, periodType = 'MONTHLY') => {
    return axiosClient.post(`/dashboard-periods/rebuild`, {
      roleName,
      periodType
    });
  }
};
