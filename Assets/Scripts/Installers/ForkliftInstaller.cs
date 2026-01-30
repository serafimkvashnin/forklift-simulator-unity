using ForkliftSimulator.Core.Configs;
using ForkliftSimulator.Core.Interfaces;
using ForkliftSimulator.Engine;
using ForkliftSimulator.Input;
using ForkliftSimulator.Mechanism;
using ForkliftSimulator.Physics;
using UnityEngine;
using Zenject;

namespace ForkliftSimulator.Installers
{
    public class ForkliftInstaller : MonoInstaller
    {
        [SerializeField] private ForkliftConfig _config;
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private WheelCollider[] _wheelColliders;
        [SerializeField] private Transform[] _wheelMeshes;
        [SerializeField] private Transform _forkTransform;
        [SerializeField] private Transform _mastTransform;

        public override void InstallBindings()
        {
            Container.BindInstance(_config);
            Container.BindInstance(_rigidbody);
            Container.Bind<WheelCollider[]>().WithId("WheelColliders").FromInstance(_wheelColliders);
            Container.Bind<Transform[]>().WithId("WheelMeshes").FromInstance(_wheelMeshes);
            Container.Bind<Transform>().WithId("ForkTransform").FromInstance(_forkTransform);
            Container.Bind<Transform>().WithId("MastTransform").FromInstance(_mastTransform);

            Container.BindInterfacesAndSelfTo<ForkliftInputHandler>().AsSingle();
            Container.BindInterfacesAndSelfTo<ForkliftEngine>().AsSingle();
            Container.Bind<IForkliftPhysics>().To<ForkliftPhysics>().AsSingle();
            Container.BindInterfacesAndSelfTo<ForkMechanism>().AsSingle();
            Container.BindInterfacesAndSelfTo<ForkliftFacade>().AsSingle();
        }
    }
}
