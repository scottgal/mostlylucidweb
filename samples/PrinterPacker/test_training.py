"""Run python -m unittest after the C# generator. No model files are written."""
import unittest

import torch

from train import attempts, batch_rows, context, fit, ids, labels, metrics, rank, validation


class TrainingTests(unittest.TestCase):
    def test_replay_and_control_see_the_same_compact_examples(self):
        torch.manual_seed(71)
        replay = [batch_rows("replay") for _ in range(60)]
        torch.manual_seed(71)
        for batch in replay:
            self.assertTrue((batch[:64] % 2 == 0).all())
            self.assertTrue((batch[64:] % 2 == 1).all())
            self.assertTrue(torch.equal(batch[64:], batch_rows("control")))

    def test_failed_search_pays_for_the_whole_list(self):
        hits = torch.tensor([[True, False, True], [False, True, True], [False, False, False]])
        self.assertEqual(attempts(hits).tolist(), [1, 2, 3])

    def test_frequency_uses_the_correct_width_even_in_a_mixed_batch(self):
        mixed = rank(None, torch.tensor([7200, 7201]))
        for offset in (0, 1):
            counts = labels[offset:7200:2].sum(0)
            self.assertTrue(torch.equal(mixed[offset], counts.argsort(descending=True, stable=True)))

    def test_order_and_fine_tuning_do_not_change_the_original_model(self):
        model = fit("linear")
        products, plate = ids[validation], context[validation]
        with torch.no_grad():
            original = model(products, plate)
            torch.testing.assert_close(original, model(products.flip(1), plate), rtol=1e-5, atol=1e-5)
        adapted = fit("linear", mode="freeze", base=model)
        self.assertTrue(torch.equal(model.table.weight, adapted.table.weight))
        self.assertTrue(torch.equal(original, model(products, plate)))
        self.assertEqual(metrics(model, validation), [467, 621, 3753])


if __name__ == "__main__":
    unittest.main()
