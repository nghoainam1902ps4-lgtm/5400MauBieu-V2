using Ninject;

namespace Models.Helpers;

public static class MauBieuIoc
{
	public static IKernel Kernel;

	public static void SetServiceLocator(IKernel kernel)
	{
		Kernel = kernel;
	}
}
