using ForkliftSimulator.Cargo;
using ForkliftSimulator.Core.Configs;
using ForkliftSimulator.Core.Interfaces;
using UnityEngine;
using Zenject;

namespace ForkliftSimulator.Installers
{
    public class CargoInstaller : MonoInstaller
    {
        [SerializeField] private CargoConfig _config;
        [SerializeField] private GameObject _cargoPrefab;

        public override void InstallBindings()
        {
            Container.BindInstance(_config);
            Container.Bind<GameObject>().WithId("CargoPrefab").FromInstance(_cargoPrefab);

            Container.Bind<ICargoAnimator>().To<CargoAnimator>().AsSingle();
            Container.BindInterfacesAndSelfTo<CargoController>().AsSingle();
        }
    }
}
