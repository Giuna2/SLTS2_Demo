using System;

namespace MegaCrit.Sts2.Core.Saves;

public readonly struct SaveBatchScope : IDisposable
{
	private readonly SaveManager _saveManager;

	public SaveBatchScope(SaveManager saveManager)
	{
		_saveManager = saveManager;
	}

	public void Dispose()
	{
		_saveManager.EndSaveBatch();
	}
}
